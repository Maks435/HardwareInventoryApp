using HardwareInventoryApp.Models;
using Microsoft.Data.Sqlite;

namespace HardwareInventoryApp.Services;

public class DatabaseService
{
    private readonly string _databaseDirectory;
    private readonly string _databasePath;
    private readonly string _connectionString;

    public DatabaseService()
    {
        _databaseDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        _databasePath = Path.Combine(_databaseDirectory, "hardware_inventory.db");
        _connectionString = $"Data Source={_databasePath}";
    }

    public string DatabaseFileName => _databasePath;

    public string DatabaseDirectory => _databaseDirectory;

    public void Initialize()
    {
        Directory.CreateDirectory(_databaseDirectory);

        using var connection = CreateConnection();
        connection.Open();

        ExecuteNonQuery(connection, """
            CREATE TABLE IF NOT EXISTS Computers
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                InventoryNumber TEXT NOT NULL UNIQUE,
                ComputerName TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                LastScanAt TEXT NULL
            );
        """);

        ExecuteNonQuery(connection, """
            CREATE TABLE IF NOT EXISTS DeviceSnapshots
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ComputerId INTEGER NOT NULL,
                ScanTime TEXT NOT NULL,
                DeviceCount INTEGER NOT NULL,
                Comment TEXT NULL,
                FOREIGN KEY (ComputerId) REFERENCES Computers(Id)
            );
        """);

        ExecuteNonQuery(connection, """
            CREATE TABLE IF NOT EXISTS Devices
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                SnapshotId INTEGER NOT NULL,
                DeviceInstanceId TEXT NOT NULL,
                Name TEXT NOT NULL,
                ClassName TEXT NOT NULL,
                Manufacturer TEXT NOT NULL,
                Status TEXT NOT NULL,
                Description TEXT NOT NULL,
                FOREIGN KEY (SnapshotId) REFERENCES DeviceSnapshots(Id)
            );
        """);

        ExecuteNonQuery(connection, """
            CREATE TABLE IF NOT EXISTS ChangeLog
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ComputerId INTEGER NOT NULL,
                ChangeTime TEXT NOT NULL,
                ChangeType TEXT NOT NULL,
                DeviceInstanceId TEXT NOT NULL,
                DeviceName TEXT NOT NULL,
                OldValue TEXT NOT NULL,
                NewValue TEXT NOT NULL,
                FOREIGN KEY (ComputerId) REFERENCES Computers(Id)
            );
        """);
    }

    public List<ComputerInfo> GetAllComputers()
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, InventoryNumber, ComputerName, CreatedAt, LastScanAt
            FROM Computers
            ORDER BY InventoryNumber;
        """;

        var computers = new List<ComputerInfo>();

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            string? lastScanAtValue = reader.IsDBNull(4) ? null : reader.GetString(4);

            computers.Add(new ComputerInfo
            {
                Id = reader.GetInt32(0),
                InventoryNumber = reader.GetString(1),
                ComputerName = reader.GetString(2),
                CreatedAt = DateTime.Parse(reader.GetString(3)),
                LastScanAt = string.IsNullOrWhiteSpace(lastScanAtValue) ? null : DateTime.Parse(lastScanAtValue)
            });
        }

        return computers;
    }

    public ComputerInfo GetOrCreateComputer(string inventoryNumber)
    {
        if (string.IsNullOrWhiteSpace(inventoryNumber))
        {
            throw new ArgumentException("Інвентарний номер не може бути порожнім.", nameof(inventoryNumber));
        }

        inventoryNumber = inventoryNumber.Trim();

        using var connection = CreateConnection();
        connection.Open();

        ComputerInfo? existingComputer = GetComputerByInventoryNumber(connection, inventoryNumber);

        if (existingComputer != null)
        {
            return existingComputer;
        }

        using var insertCommand = connection.CreateCommand();
        insertCommand.CommandText = """
            INSERT INTO Computers (InventoryNumber, ComputerName, CreatedAt, LastScanAt)
            VALUES ($inventoryNumber, $computerName, $createdAt, NULL);

            SELECT last_insert_rowid();
        """;

        insertCommand.Parameters.AddWithValue("$inventoryNumber", inventoryNumber);
        insertCommand.Parameters.AddWithValue("$computerName", Environment.MachineName);
        insertCommand.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("O"));

        long newId = (long)(insertCommand.ExecuteScalar() ?? 0L);

        return new ComputerInfo
        {
            Id = (int)newId,
            InventoryNumber = inventoryNumber,
            ComputerName = Environment.MachineName,
            CreatedAt = DateTime.Now,
            LastScanAt = null
        };
    }

    public int SaveSnapshot(string inventoryNumber, List<DeviceInfo> devices, string comment = "")
    {
        var computer = GetOrCreateComputer(inventoryNumber);

        using var connection = CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            int snapshotId = InsertSnapshot(connection, transaction, computer.Id, devices.Count, comment);

            foreach (var device in devices)
            {
                InsertDevice(connection, transaction, snapshotId, device);
            }

            UpdateComputerLastScanTime(connection, transaction, computer.Id);

            transaction.Commit();

            return snapshotId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public List<DeviceSnapshot> GetSnapshots(string inventoryNumber)
    {
        using var connection = CreateConnection();
        connection.Open();

        ComputerInfo? computer = GetComputerByInventoryNumber(connection, inventoryNumber);

        if (computer == null)
        {
            return new List<DeviceSnapshot>();
        }

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, ComputerId, ScanTime, DeviceCount, Comment
            FROM DeviceSnapshots
            WHERE ComputerId = $computerId
            ORDER BY datetime(ScanTime) DESC, Id DESC;
        """;

        command.Parameters.AddWithValue("$computerId", computer.Id);

        var snapshots = new List<DeviceSnapshot>();

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            snapshots.Add(new DeviceSnapshot
            {
                Id = reader.GetInt32(0),
                ComputerId = reader.GetInt32(1),
                ScanTime = DateTime.Parse(reader.GetString(2)),
                DeviceCount = reader.GetInt32(3),
                Comment = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
            });
        }

        return snapshots;
    }

    public int GetSnapshotCount(string inventoryNumber)
    {
        using var connection = CreateConnection();
        connection.Open();

        ComputerInfo? computer = GetComputerByInventoryNumber(connection, inventoryNumber);

        if (computer == null)
        {
            return 0;
        }

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*)
            FROM DeviceSnapshots
            WHERE ComputerId = $computerId;
        """;

        command.Parameters.AddWithValue("$computerId", computer.Id);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public List<DeviceInfo> GetLatestSnapshotDevices(string inventoryNumber)
    {
        using var connection = CreateConnection();
        connection.Open();

        ComputerInfo? computer = GetComputerByInventoryNumber(connection, inventoryNumber);

        if (computer == null)
        {
            return new List<DeviceInfo>();
        }

        int? latestSnapshotId = GetLatestSnapshotId(connection, computer.Id);

        if (latestSnapshotId == null)
        {
            return new List<DeviceInfo>();
        }

        return GetDevicesBySnapshotId(connection, latestSnapshotId.Value);
    }

    public bool HasSnapshot(string inventoryNumber)
    {
        using var connection = CreateConnection();
        connection.Open();

        ComputerInfo? computer = GetComputerByInventoryNumber(connection, inventoryNumber);

        if (computer == null)
        {
            return false;
        }

        return GetLatestSnapshotId(connection, computer.Id) != null;
    }

    public void SaveChanges(string inventoryNumber, List<DeviceChange> changes)
    {
        if (changes.Count == 0)
        {
            return;
        }

        var computer = GetOrCreateComputer(inventoryNumber);

        using var connection = CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            foreach (var change in changes)
            {
                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = """
                    INSERT INTO ChangeLog
                    (
                        ComputerId,
                        ChangeTime,
                        ChangeType,
                        DeviceInstanceId,
                        DeviceName,
                        OldValue,
                        NewValue
                    )
                    VALUES
                    (
                        $computerId,
                        $changeTime,
                        $changeType,
                        $deviceInstanceId,
                        $deviceName,
                        $oldValue,
                        $newValue
                    );
                """;

                command.Parameters.AddWithValue("$computerId", computer.Id);
                command.Parameters.AddWithValue("$changeTime", change.ChangeTime.ToString("O"));
                command.Parameters.AddWithValue("$changeType", change.ChangeType);
                command.Parameters.AddWithValue("$deviceInstanceId", change.DeviceInstanceId);
                command.Parameters.AddWithValue("$deviceName", change.DeviceName);
                command.Parameters.AddWithValue("$oldValue", change.OldValue);
                command.Parameters.AddWithValue("$newValue", change.NewValue);

                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public List<DeviceChange> GetChangeLog(string inventoryNumber)
    {
        using var connection = CreateConnection();
        connection.Open();

        ComputerInfo? computer = GetComputerByInventoryNumber(connection, inventoryNumber);

        if (computer == null)
        {
            return new List<DeviceChange>();
        }

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                Id,
                ComputerId,
                ChangeTime,
                ChangeType,
                DeviceInstanceId,
                DeviceName,
                OldValue,
                NewValue
            FROM ChangeLog
            WHERE ComputerId = $computerId
            ORDER BY datetime(ChangeTime) DESC, Id DESC;
        """;

        command.Parameters.AddWithValue("$computerId", computer.Id);

        var changes = new List<DeviceChange>();

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            changes.Add(new DeviceChange
            {
                Id = reader.GetInt32(0),
                ComputerId = reader.GetInt32(1),
                ChangeTime = DateTime.Parse(reader.GetString(2)),
                ChangeType = reader.GetString(3),
                DeviceInstanceId = reader.GetString(4),
                DeviceName = reader.GetString(5),
                OldValue = reader.GetString(6),
                NewValue = reader.GetString(7)
            });
        }

        return changes;
    }

    public int GetSavedComputerCount()
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Computers;";

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void ClearChangeLog(string inventoryNumber)
    {
        using var connection = CreateConnection();
        connection.Open();

        ComputerInfo? computer = GetComputerByInventoryNumber(connection, inventoryNumber);

        if (computer == null)
        {
            return;
        }

        using var command = connection.CreateCommand();
        command.CommandText = """
            DELETE FROM ChangeLog
            WHERE ComputerId = $computerId;
        """;

        command.Parameters.AddWithValue("$computerId", computer.Id);
        command.ExecuteNonQuery();
    }

    public void DeleteComputer(string inventoryNumber)
    {
        using var connection = CreateConnection();
        connection.Open();

        ComputerInfo? computer = GetComputerByInventoryNumber(connection, inventoryNumber);

        if (computer == null)
        {
            return;
        }

        using var transaction = connection.BeginTransaction();

        try
        {
            using (var deleteDevicesCommand = connection.CreateCommand())
            {
                deleteDevicesCommand.Transaction = transaction;
                deleteDevicesCommand.CommandText = """
                    DELETE FROM Devices
                    WHERE SnapshotId IN
                    (
                        SELECT Id
                        FROM DeviceSnapshots
                        WHERE ComputerId = $computerId
                    );
                """;

                deleteDevicesCommand.Parameters.AddWithValue("$computerId", computer.Id);
                deleteDevicesCommand.ExecuteNonQuery();
            }

            using (var deleteSnapshotsCommand = connection.CreateCommand())
            {
                deleteSnapshotsCommand.Transaction = transaction;
                deleteSnapshotsCommand.CommandText = """
                    DELETE FROM DeviceSnapshots
                    WHERE ComputerId = $computerId;
                """;

                deleteSnapshotsCommand.Parameters.AddWithValue("$computerId", computer.Id);
                deleteSnapshotsCommand.ExecuteNonQuery();
            }

            using (var deleteChangeLogCommand = connection.CreateCommand())
            {
                deleteChangeLogCommand.Transaction = transaction;
                deleteChangeLogCommand.CommandText = """
                    DELETE FROM ChangeLog
                    WHERE ComputerId = $computerId;
                """;

                deleteChangeLogCommand.Parameters.AddWithValue("$computerId", computer.Id);
                deleteChangeLogCommand.ExecuteNonQuery();
            }

            using (var deleteComputerCommand = connection.CreateCommand())
            {
                deleteComputerCommand.Transaction = transaction;
                deleteComputerCommand.CommandText = """
                    DELETE FROM Computers
                    WHERE Id = $computerId;
                """;

                deleteComputerCommand.Parameters.AddWithValue("$computerId", computer.Id);
                deleteComputerCommand.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ClearDatabase()
    {
        using var connection = CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            ExecuteNonQuery(connection, transaction, "DELETE FROM Devices;");
            ExecuteNonQuery(connection, transaction, "DELETE FROM DeviceSnapshots;");
            ExecuteNonQuery(connection, transaction, "DELETE FROM ChangeLog;");
            ExecuteNonQuery(connection, transaction, "DELETE FROM Computers;");

            ExecuteNonQuery(connection, transaction, "DELETE FROM sqlite_sequence WHERE name IN ('Devices', 'DeviceSnapshots', 'ChangeLog', 'Computers');");

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private SqliteConnection CreateConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    private static void ExecuteNonQuery(SqliteConnection connection, string commandText)
    {
        using var command = connection.CreateCommand();
        command.CommandText = commandText;
        command.ExecuteNonQuery();
    }

    private static void ExecuteNonQuery(SqliteConnection connection, SqliteTransaction transaction, string commandText)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = commandText;
        command.ExecuteNonQuery();
    }

    private static ComputerInfo? GetComputerByInventoryNumber(SqliteConnection connection, string inventoryNumber)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, InventoryNumber, ComputerName, CreatedAt, LastScanAt
            FROM Computers
            WHERE InventoryNumber = $inventoryNumber
            LIMIT 1;
        """;

        command.Parameters.AddWithValue("$inventoryNumber", inventoryNumber.Trim());

        using var reader = command.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        string? lastScanAtValue = reader.IsDBNull(4) ? null : reader.GetString(4);

        return new ComputerInfo
        {
            Id = reader.GetInt32(0),
            InventoryNumber = reader.GetString(1),
            ComputerName = reader.GetString(2),
            CreatedAt = DateTime.Parse(reader.GetString(3)),
            LastScanAt = string.IsNullOrWhiteSpace(lastScanAtValue) ? null : DateTime.Parse(lastScanAtValue)
        };
    }

    private static int InsertSnapshot(
        SqliteConnection connection,
        SqliteTransaction transaction,
        int computerId,
        int deviceCount,
        string comment
    )
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO DeviceSnapshots (ComputerId, ScanTime, DeviceCount, Comment)
            VALUES ($computerId, $scanTime, $deviceCount, $comment);

            SELECT last_insert_rowid();
        """;

        command.Parameters.AddWithValue("$computerId", computerId);
        command.Parameters.AddWithValue("$scanTime", DateTime.Now.ToString("O"));
        command.Parameters.AddWithValue("$deviceCount", deviceCount);
        command.Parameters.AddWithValue("$comment", comment);

        long snapshotId = (long)(command.ExecuteScalar() ?? 0L);

        return (int)snapshotId;
    }

    private static void InsertDevice(
        SqliteConnection connection,
        SqliteTransaction transaction,
        int snapshotId,
        DeviceInfo device
    )
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Devices
            (
                SnapshotId,
                DeviceInstanceId,
                Name,
                ClassName,
                Manufacturer,
                Status,
                Description
            )
            VALUES
            (
                $snapshotId,
                $deviceInstanceId,
                $name,
                $className,
                $manufacturer,
                $status,
                $description
            );
        """;

        command.Parameters.AddWithValue("$snapshotId", snapshotId);
        command.Parameters.AddWithValue("$deviceInstanceId", device.DeviceInstanceId);
        command.Parameters.AddWithValue("$name", device.Name);
        command.Parameters.AddWithValue("$className", device.ClassName);
        command.Parameters.AddWithValue("$manufacturer", device.Manufacturer);
        command.Parameters.AddWithValue("$status", device.Status);
        command.Parameters.AddWithValue("$description", device.Description);

        command.ExecuteNonQuery();
    }

    private static void UpdateComputerLastScanTime(
        SqliteConnection connection,
        SqliteTransaction transaction,
        int computerId
    )
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            UPDATE Computers
            SET LastScanAt = $lastScanAt
            WHERE Id = $computerId;
        """;

        command.Parameters.AddWithValue("$lastScanAt", DateTime.Now.ToString("O"));
        command.Parameters.AddWithValue("$computerId", computerId);

        command.ExecuteNonQuery();
    }

    private static int? GetLatestSnapshotId(SqliteConnection connection, int computerId)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id
            FROM DeviceSnapshots
            WHERE ComputerId = $computerId
            ORDER BY datetime(ScanTime) DESC, Id DESC
            LIMIT 1;
        """;

        command.Parameters.AddWithValue("$computerId", computerId);

        object? result = command.ExecuteScalar();

        if (result == null || result == DBNull.Value)
        {
            return null;
        }

        return Convert.ToInt32(result);
    }

    private static List<DeviceInfo> GetDevicesBySnapshotId(SqliteConnection connection, int snapshotId)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                DeviceInstanceId,
                Name,
                ClassName,
                Manufacturer,
                Status,
                Description
            FROM Devices
            WHERE SnapshotId = $snapshotId
            ORDER BY ClassName, Name;
        """;

        command.Parameters.AddWithValue("$snapshotId", snapshotId);

        var devices = new List<DeviceInfo>();

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            devices.Add(new DeviceInfo
            {
                DeviceInstanceId = reader.GetString(0),
                Name = reader.GetString(1),
                ClassName = reader.GetString(2),
                Manufacturer = reader.GetString(3),
                Status = reader.GetString(4),
                Description = reader.GetString(5)
            });
        }

        return devices;
    }
}
namespace EmployeeManagentSystem.Utils
{
    public class CSVFileOperationThreadPool
    {
        private readonly SemaphoreSlim semaphore;
        private readonly object fileLocksSync = new();
        private readonly Dictionary<string, FileLockEntry> fileLocks = new(GetPathComparer());

        public CSVFileOperationThreadPool(int maxConcurrentOperations)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxConcurrentOperations);
            semaphore = new SemaphoreSlim(maxConcurrentOperations);
        }

        public Task ExecuteAsync(string filePath, Func<Task> operation)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentNullException.ThrowIfNull(operation);

            return ExecuteAsync(filePath, async () =>
            {
                await operation().ConfigureAwait(false);
                return true;
            });
        }

        public async Task<TResult> ExecuteAsync<TResult>(string filePath, Func<Task<TResult>> operation)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentNullException.ThrowIfNull(operation);

            var normalizedPath = Path.GetFullPath(filePath);
            var fileLock = AcquireFileLock(normalizedPath);
            var fileLockAcquired = false;

            try
            {
                await fileLock.Semaphore.WaitAsync().ConfigureAwait(false);
                fileLockAcquired = true;

                await semaphore.WaitAsync().ConfigureAwait(false);
                try
                {
                    return await operation().ConfigureAwait(false);
                }
                finally
                {
                    semaphore.Release();
                }
            }
            finally
            {
                if (fileLockAcquired)
                {
                    fileLock.Semaphore.Release();
                }

                ReleaseFileLock(normalizedPath, fileLock);
            }
        }

        private FileLockEntry AcquireFileLock(string path)
        {
            lock (fileLocksSync)
            {
                if (!fileLocks.TryGetValue(path, out var fileLock))
                {
                    fileLock = new FileLockEntry();
                    fileLocks.Add(path, fileLock);
                }

                fileLock.ReferenceCount++;
                return fileLock;
            }
        }

        private void ReleaseFileLock(string path, FileLockEntry fileLock)
        {
            lock (fileLocksSync)
            {
                fileLock.ReferenceCount--;
                if (fileLock.ReferenceCount == 0)
                {
                    fileLocks.Remove(path);
                    fileLock.Semaphore.Dispose();
                }
            }
        }

        private static StringComparer GetPathComparer()
        {
            return OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()
                ? StringComparer.OrdinalIgnoreCase
                : StringComparer.Ordinal;
        }

        private sealed class FileLockEntry
        {
            public SemaphoreSlim Semaphore { get; } = new(1, 1);
            public int ReferenceCount { get; set; }
        }
    }
}

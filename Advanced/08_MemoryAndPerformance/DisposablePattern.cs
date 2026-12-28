using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Advanced._08_MemoryAndPerformance
{
    public class DisposablePattern
    {
        public static void Run()
        {
            using (var buffer = new NativeBuffer(256))
            {
                buffer.WriteByte(0, 42);
                Console.WriteLine($"Read from unmanaged buffer: {buffer.ReadByte(0)}");
            }

            RunAsync().GetAwaiter().GetResult();
        }

        private static async Task RunAsync()
        {
            await using var session = new AsyncConnectionSession("PrimaryDB");
            await session.ExecuteAsync("SELECT 1");
        }

        private sealed class NativeBuffer : IDisposable
        {
            private IntPtr _handle;
            private readonly int _size;
            private bool _disposed;

            public NativeBuffer(int size)
            {
                _size = size;
                _handle = Marshal.AllocHGlobal(size);
            }

            public void WriteByte(int offset, byte value)
            {
                ObjectDisposedException.ThrowIf(_disposed, this);
                if (offset < 0 || offset >= _size) throw new ArgumentOutOfRangeException(nameof(offset));
                Marshal.WriteByte(_handle, offset, value);
            }

            public byte ReadByte(int offset)
            {
                ObjectDisposedException.ThrowIf(_disposed, this);
                if (offset < 0 || offset >= _size) throw new ArgumentOutOfRangeException(nameof(offset));
                return Marshal.ReadByte(_handle, offset);
            }

            public void Dispose()
            {
                Dispose(disposing: true);
                GC.SuppressFinalize(this);
            }

            private void Dispose(bool disposing)
            {
                if (_disposed) return;

                if (_handle != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(_handle);
                    _handle = IntPtr.Zero;
                    Console.WriteLine("Unmanaged memory freed via Dispose.");
                }

                _disposed = true;
            }

            ~NativeBuffer() => Dispose(disposing: false);
        }

        private sealed class AsyncConnectionSession : IAsyncDisposable
        {
            private readonly MemoryStream _stream = new();
            private readonly string _name;

            public AsyncConnectionSession(string name) => _name = name;

            public async Task ExecuteAsync(string command)
            {
                byte[] payload = System.Text.Encoding.UTF8.GetBytes(command);
                await _stream.WriteAsync(payload);
                Console.WriteLine($"Executed '{command}' on {_name}.");
            }

            public async ValueTask DisposeAsync()
            {
                await _stream.FlushAsync();
                await _stream.DisposeAsync();
                Console.WriteLine($"Async session '{_name}' disposed.");
            }
        }
    }
}
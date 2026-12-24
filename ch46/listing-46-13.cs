// Listing 46.13: a handle that closes itself
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

using (var block = new NativeBlock(1_000))
{
    Marshal.WriteInt32(block.DangerousGetHandle(), 1965);
    Console.WriteLine($"in the block: {Marshal.ReadInt32(block.DangerousGetHandle())}, closed: {block.IsClosed}, invalid: {block.IsInvalid}");
}
Console.WriteLine("and now without Dispose:");
Forget();
GC.Collect();                                                  // only for the demonstration
GC.WaitForPendingFinalizers();

[MethodImpl(MethodImplOptions.NoInlining)]
static void Forget() => _ = new NativeBlock(2_000);

// A piece of memory outside of the heap. There is no finalizer here, and no Dispose: SafeHandle has both
sealed class NativeBlock : SafeHandleZeroOrMinusOneIsInvalid
{
    private readonly int size;

    public NativeBlock(int size) : base(ownsHandle: true)
    {
        this.size = size;
        SetHandle(Marshal.AllocHGlobal(size));
    }

    protected override bool ReleaseHandle()                    // called exactly once, when nobody uses the handle any more
    {
        Marshal.FreeHGlobal(handle);
        Console.WriteLine($"  {size} bytes given back");
        return true;
    }
}

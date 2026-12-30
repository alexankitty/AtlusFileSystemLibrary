namespace AtlusFileSystemLibrary.Common.IO
{
    public static class Unsafe
    {
        public static TDest ReinterpretCast<TSource, TDest>( TSource source )
        {
            return System.Runtime.CompilerServices.Unsafe.As<TSource, TDest>( ref source );
        }

        public static void ReinterpretCast<TSource, TDest>( TSource source, out TDest destination )
        {
            destination = System.Runtime.CompilerServices.Unsafe.As<TSource, TDest>( ref source );
        }
    }
}

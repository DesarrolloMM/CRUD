namespace LibrosAPI.Exceptions
{
    public class LibroNoEncontradoException: Exception
    {
        public LibroNoEncontradoException(string mensaje, Exception? innerException = null) 
            : base(mensaje, innerException) { }

    }
}

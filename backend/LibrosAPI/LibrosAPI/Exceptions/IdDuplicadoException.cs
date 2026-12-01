namespace LibrosAPI.Exceptions
{
    public class IdDuplicadoException: Exception
    {
        public IdDuplicadoException(string mensaje, Exception? innerException = null):base (mensaje, innerException) {}
    }
}

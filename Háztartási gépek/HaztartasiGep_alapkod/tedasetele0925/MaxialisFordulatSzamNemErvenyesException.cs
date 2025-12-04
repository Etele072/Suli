
namespace ZH2_NAP_APP
{
    [Serializable]
    internal class MaxialisFordulatSzamNemErvenyesException : Exception
    {
        public MaxialisFordulatSzamNemErvenyesException()
        {
        }

        public MaxialisFordulatSzamNemErvenyesException(string? message) : base(message)
        {
        }

        public MaxialisFordulatSzamNemErvenyesException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
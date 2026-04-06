namespace Entidades
{
    public class E_SendMessages
    {
        public string Contenido { get; set; }
        public string Error { get; set; }

        public E_SendMessages(string Contenido_, string Error_)
        {
            this.Contenido = Contenido_;
            this.Error = Error_;
        }
    }
}

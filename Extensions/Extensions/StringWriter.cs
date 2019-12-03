using System.Text;

namespace Extensions
{
    class StringWriter : System.IO.StringWriter
    {
        public override Encoding Encoding { get; }

        public StringWriter(StringBuilder sb) : base(sb)
        {
            Encoding = Encoding.Unicode;
        }

        public StringWriter(StringBuilder sb, Encoding encoding) : base(sb)
        {
            Encoding = encoding;
        }

        public StringWriter(Encoding encoding)
        {
            Encoding = encoding;
        }
    }
}

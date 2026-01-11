namespace Dummy
{
    internal class CommandPayload
    {
        public int Target { get; set; }

        public int Command { get; set; }

        public string Value { get; set; } = string.Empty;
    }
}

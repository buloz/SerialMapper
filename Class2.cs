namespace Dummy
{
    internal class Class2 : CommandBase
    {
        public Target Target { get; set; }

        public Value2 Value { get; set; }

        public override Command Command => Command.Bar;

        public override object GetValue()
        {
            return Value;
        }
    }
}

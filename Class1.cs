namespace Dummy
{
    internal class Class1 : CommandBase
    {
        public Target Target { get; set; }

        public Value1 Value { get; set; }

        public override Command Command => Command.Foo;

        public override object GetValue()
        {
            return Value;
        }
    }
}

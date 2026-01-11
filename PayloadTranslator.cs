using System.Text.Json;

namespace Dummy
{
    internal static class PayloadTranslator
    {
        public static CommandPayload ToPayload(
            CommandBase cmd)
        {
            if (cmd == null)
            {
                throw new ArgumentNullException(nameof(cmd));
            }

            var payload = new CommandPayload
            {
                Target = (int)cmd.Target,
                Command = (int)cmd.Command,
                Value = JsonSerializer.Serialize(cmd.GetValue())
            };
            return payload;
        }
    }
}

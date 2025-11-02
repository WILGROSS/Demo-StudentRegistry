using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistry.Services
{
    public class InputHandlerService
    {
        public string GetUserInput()
        {
            return Console.ReadLine() ?? string.Empty;
        }

        public int GetUserInputAsInt()
        {
            while (true)
            {
                string input = Console.ReadLine() ?? string.Empty;
                if (int.TryParse(input, out int result))
                {
                    return result;
                }
                Console.WriteLine("Ogiltig inmatning. Vänligen ange ett giltigt heltal:");
            }
        }

        public bool GetUserInputAsBool()
        {
            while (true)
            {
                string input = Console.ReadLine() ?? string.Empty;
                if (input.Equals("ja", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                else if (input.Equals("nej", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                Console.WriteLine("Ogiltig inmatning. Vänligen ange 'ja' eller 'nej':");
            }
        }
    }
}

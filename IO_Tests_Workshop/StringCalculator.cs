using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop1
{
    public class StringCalculator
    {
        public int Calculate(string arg)
        {
            if (string.IsNullOrEmpty(arg)) return 0;

            List<string> delimiters = new List<string> { ",", "\n" };
            string data = arg;

            if (arg.StartsWith("//"))
            {
                int headerEnd = arg.IndexOf('\n');

                if (headerEnd != -1)
                {
                    string header = arg.Substring(2, headerEnd - 2);
                    if (header.StartsWith("[") && header.EndsWith("]"))
                    {
                        var customDelims = header.Split(new[] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
                        delimiters.AddRange(customDelims);
                    }
                    else
                    {
                        delimiters.Add(header);
                    }
                    data = arg.Substring(headerEnd + 1);
                }
                else
                {
                    delimiters.Add(arg[2].ToString());
                    data = arg.Substring(3);
                }
            }

            var numbers = data.Split(delimiters.ToArray(), StringSplitOptions.RemoveEmptyEntries);
            int sum = 0;

            foreach (var number in numbers)
            {
                if (!int.TryParse(number, out int parsedNumber))
                {
                    throw new FormatException($"The value '{number}' is not a valid integer.");
                }

                if (parsedNumber < 0)
                {
                    throw new FormatException($"Negative numbers are not allowed: '{parsedNumber}'.");
                }

                if (parsedNumber <= 1000)
                {
                    sum += parsedNumber;
                }
            }

            return sum;
        }
    }
}

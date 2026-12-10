using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_BasicPrograms.Day01
{
    public class ReverseString
    {
        public  string Reverse(string str)
        {
            string inputstring=str;
            char[] chars=inputstring.ToCharArray();
            StringBuilder ReverseOutput = new StringBuilder();
            for(int i=chars.Length-1;i>=0;i--)
            {
                ReverseOutput.Append(chars[i]);
            }
            return ReverseOutput.ToString();
        }
    }
}

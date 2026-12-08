using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.ProcenkoVA.Sprint3.Task3.V15.Lib
{
    public class DataService : ISprint3Task3V15
    {
        public int GetMinCharCount(string value, char item)
        {
            int count = 0;
            int min = int.MaxValue;

            foreach (char chr in value)
            {
                if (chr == item)
                {
                    count++;
                }
                else
                {
                    if (count > 0 && count < min)
                    {
                        min = count;
                    }
                    count = 0;
                }
            }

            if (count > 0 && count < min)
            {
                min = count;
            }

            return min == int.MaxValue ? 0 : min;
        }
    }
}
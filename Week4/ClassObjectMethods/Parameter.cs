namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        // TODO 1
        public void Increase(ref int number)
        {
            number += 10;
        }

        // TODO 2
        public void GetFullName(out string fullname)
        {
            fullname = "Sahayata Shahi";
        }

        // TODO 3
        public int SumAll(params int[] numbers)
        {
            int total = 0;

            foreach (int num in numbers)
            {
                total += num;
            }

            return total;
        }
    }
}
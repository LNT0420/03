namespace _03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test std1 = new Test(78, 72);
            Test std2 = new Test(78, 72);

            std1.SetMid(88);
            std1.SetFinal(82);

            Console.WriteLine("1:"+std1.GetAVG().ToString());

            int mid = std2.GetMid();
            int final = std2.GetFinal();

            Console.WriteLine(((mid+final)/2.0).ToString());


        }
    }
}

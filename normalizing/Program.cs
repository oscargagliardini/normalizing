namespace normalizing
{
    internal class Program
    {
        static float[] norm(float[] v)
        {
            float[] v2= new float[v.Length];
            float media=0;
            v2[0] = (v[0]*2+v[1])/3;

            for (int i = 1; i < v.Length-1; i++)
            {
                media=(v[i]+v[i+1]+v[i-1])/3;                
                v2[i]=media;
            }
            return v2;
        }
        static bool cm(int[] vet)
        {
            int quadrato = 0;
            for (int i = 0; i < vet.Length; i++)
            {
                quadrato=vet[i-1]*vet[i-1];

                if (quadrato<vet[i])
                {
                    return false;
                }
            }
            return true;
        }
        static 
        static void Main(string[] args)
        {
            Console.WriteLine("dimmi il numero dell esercizio che vuoi provare");
            int n=Convert.ToInt32 (Console.ReadLine());
            if (n == 1)
            {
                Console.WriteLine("Hello, World!");
                float[] v1 = { 1, 2, 7, 4, 5 };

                float[] risultato = norm(v1);
            }
            if (n == 2)
            {
                int[] v1 = { 1, 2, 3, 4};   

                bool r=cm(v1);

                if (r==false)
                {
                    Console.WriteLine(false);
                }
                else
                {
                    Console.WriteLine(true);
                }

            }
            if (n == 3)
            {
                int[] v1 = { 1,2, 3, 4};
                int[] v2 = { 1, 2, 5, 9 };

            }

        } 
    }
}

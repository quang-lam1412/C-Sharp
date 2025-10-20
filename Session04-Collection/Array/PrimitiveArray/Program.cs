namespace PrimitiveArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayWithArrayV4();
        }


        public static void PlayWithArrayV4()
        {
            //double[] v = new double[7] { 5, 10, 15, 20, 25, 30, 35 }; ok
            //double[] v = new double[] { 5, 10, 15, 20, 25, 30, 35 }; ok
            double[] v = { 5, 10, 15, 20, 25, 30, 35 };//ok new ngầm
            //nếu ta bt trc mảng có bao nhiêu calue cụ thể mỗi calue thì ta new kiểu này cho nhanh
            //cách này chỉ dùng khi bt trc calue 
            //thường ng dùng cách sv3 tuk là khai báo sẵn 1 cái mảng dài số phần tử tồi từ từ điền value vào sau
            //double[] v = new double[1000]; v[0]= 1 , v[10]=10...
            for (int i = 0; i < v.Length; i++)
            {
                Console.WriteLine($"v [{i}] = {v[i]}");
            }
            Console.WriteLine("the list of the numbers printed by for each");
            //toán tử với mỗi / với mọi a ngượi trong toán tập hợp
            foreach (double x in v)//for (double x : v)
            {
                Console.WriteLine(x);//với mỗi x , x là con double , x có thể mang giấ trị của từng biến [i] trong mảng v
                //x = v[0], x = v[1], x = v[2]...
                //in x tức là in từng v[i]
                //có thể thay bằng lệnh var x in v
                //                          x rơi vào đám biến v
                //                          mỗi v là 1 cón double 
                //                          x là double
            }
        }
        public static void PlayWithArrayV3()
        {
            double v1 = 0, v2 = 10, v3 = 50, v4 = 100, v5, v6, v7;

            double[] v = new double[70];//ta đc 8 biến , 1 biến con trỏ v, và 7 biến lẻ v[0], v[1], v[2]...
            //in biến trong mảnh thay vì dùng từng biến lẻ ta dùng for cho nhanh
           
            Console.WriteLine("The list of rain volumes");
            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine(v[i]);
            }//vùng new nếu k nói năng gì cả mang defaukt số sẽ là 0
            //hoàn toàn khác khai báo lẻ , khai báo lẻ mà k gán giá trị rác!!!!! cấm xài!!!!
            v[0] = 5;
            v[1] = 10;
            v[2] = 15;
            v[3] = 20;
            Console.WriteLine("The list of rain volumes again");
            for (int i = 0; i < v.Length; i++)
            {
                Console.WriteLine(v[i]);
            }//v[0]. có mang ú nghĩa gì k?
            //chấm làm cái méo gì, khi v[0] đang là cón số 6 giá trị thì j nx
            //dấu chấm chỉ dành cho 
        }
        public static void PlayWithArrayV2()
        {
            double v1 = 0, v2 = 10, v3 = 50, v4 = 100, v5, v6, v7;
            
            double[] v = new double[7];//ta đc 8 biến 
            //1 biến má mì v,
            //7 biến truyền thống  v[0] v[1] v[2] v[... index từ 0]
            
            Console.WriteLine("v [0]: " + v[0]);
            Console.WriteLine("v [1]: " + v[1]);
            Console.WriteLine("v [5]: " + v[5]);
            Console.WriteLine("v [6]: " + v[6]);
            Console.WriteLine("v length? : " + v.Length);
            //mảng là kỹ thuật khai báo nhiều biến cùng một lúc , ở sát nhau trong ram, các biến xài chunng 1 tên , để phan biệt biến ra dùng[index tính từ 0]
            //tên mảng là tên chung của các biến sẽ là biến má mì biến con trỏ trỏ vùng new
            
        }



        //tui cần lưu trữ lượng mua trong tuần trc (1 tuần có 7 ngày) 
        //nâng cấp lưu lượng mưa của tháng , năm , thập kỉ, thế kỷ
        public static void PlayWithArrayV1()
        {
            double v1=0, v2=10, v3=50, v4=100, v5, v6, v7; //khai báo lẻ nhiều biến cùng lúc cùng kiểu khac tên 
            //trong ram có 7 vùng riêng biệt, mỗi vùng ram 1 gên gọi 
            //7* 8 = 56 byte (biến double ngốn 8 bytes/8 tầng lầu)
            //Console.WriteLine($"The rain volume: {v1} | {v2} | {v3} | {v4} | {v5} | {v6} | {v7}");//error 2 biến cuối chưa gán value thì k đc xài
            //khai báo biến trng hàm mà k gán value sẽ mang rác  cấm xài!
            //khai báo biến mà k gán value thì sẽ mang default nếu biến là property /backing field của object classs
            Console.WriteLine($"The rain volume: {v1} | {v2} | {v3} | {v4} ");
            //khai báo lẻ tùng biến chỉ hiệu quả nếu có ít biến
            //nếu có nhiều biến kiểu khai báo lẻ k ổn
            //lượng mưa 1 tháng 1 năm 5 năm khai báo biến cực nhiều 30 biến 365 biến khai báo lẻ chết chăc!!!!!
            //dùng mảng - array để khai báo nhiều biến cho hiệu quả
            //dùng list /arraylist còn hiệu quả hơn cả mảng luôn !
            //nhưng biết code 
        }
    }
}

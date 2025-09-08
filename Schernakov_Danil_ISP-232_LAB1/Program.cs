namespace Schernakov_Danil_ISP_232_LAB1
{
    internal class Program
    {
        static void Main(string[] args)
        {   /*/*1 задание*/
            Console.WriteLine("=== Задание 1 ===");

            // Создаем переменные с значениями
            string game = "Cyberpunk 2077";
            string movie = "Interstellar";
            string anime = "Jujutsu Kaisen";
            int number = 7;
            double piValue = 3.14159;
            char letter = 'S';

            // Выводим на консоль
            Console.WriteLine("Мои предпочтения:");
            Console.WriteLine($"Любимая игра: {game}");
            Console.WriteLine($"Любимое кино: {movie}");
            Console.WriteLine($"Любимое аниме: {anime}");
            Console.WriteLine($"Любимая цифра: {number}");
            Console.WriteLine($"Число Пи: {piValue}");
            Console.WriteLine($"Любимая буква: {letter}");
            Console.WriteLine();



            //2 задание
            Console.WriteLine("2№ Напишите программу, которая выводит на 4 строчках I need more power!");
            Console.Write("введите первое слово - ");
            string pervoe = Console.ReadLine();
            Console.Write("введите второе слово - ");
            string vtoroe = Console.ReadLine();
            Console.Write("введите третье слово - ");
            string tre = Console.ReadLine();
            Console.Write("введите четвёртое слово - ");
            string chet = Console.ReadLine();

            Console.WriteLine($"{pervoe}\n{vtoroe}\n{tre}\n{chet}");

            //3 задание
            Console.WriteLine("3№ Выведите на консоль следующую фразу: Hello There");
            string vivods = "Hello There";
            Console.WriteLine(vivods);

            //4 задание
            Console.WriteLine("4№ В наличии есть клавиатура, мышка, монитор и сисетмный блок");
            Console.Write("Клавиатура - ");
            int keyboars = int.Parse(Console.ReadLine());
            Console.Write("Мышка - ");
            int mouse = int.Parse(Console.ReadLine());
            Console.Write("Монитор - ");
            int Monitor = int.Parse(Console.ReadLine());
            Console.Write("Системный блок - ");
            int System_block = int.Parse(Console.ReadLine());
            int summa = keyboars + mouse + Monitor + System_block;
            Console.WriteLine("Сколько будет стоить три компьютера?");
            int PC = summa * 3;
            Console.WriteLine($"Три компьютера будет стоить - {PC}");

            //5 задание
            Console.WriteLine("5№ Введите числа двух переменных a и b");
            Console.Write("Переменная a - ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Переменная b - ");
            int b = int.Parse(Console.ReadLine());

            int primer = 3 * (a + b) * (a + b) * (a + b) + 275 * b * b - 127 * a - 41;
            Console.WriteLine($"{primer}");

            //6 задание
            Console.Write("6№ Введите ваше имя - ");
            string name = Console.ReadLine();
            Console.Write("Введите ваш возраст - ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine($"Привет, {name}");
            Console.WriteLine($"Сейчас тебе {age} лет.");
            Console.WriteLine($"В следующем году тебе будет {age + 1}");

            //7 задание
            Console.Write("7№ Введите ваше имя - ");
            string Name = Console.ReadLine();
            Console.Write("Введите ваш возраст - ");
            int Age = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш город - ");
            string city = Console.ReadLine();
            Console.WriteLine($"Привет, {Name}! Тебе {Age} лет и ты живёшь в городе {city}.");

            //8 задание
            Console.Write("8№ Введите температуру в градусах Цельсия: ");
            double celsius = double.Parse(Console.ReadLine());
            double fahrenheit = celsius * 9 / 5 + 32;
            Console.WriteLine($"Температура: {fahrenheit}°F");
        }
    }
}

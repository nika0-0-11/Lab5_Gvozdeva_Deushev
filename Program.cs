/*
void SayHello() => Console.WriteLine("Hello");*/



/*void SayHello(){
    Console.WriteLine("Hello");
}*//*
SayHello();*/

/*Console.Write("Введите ваше имя: ");
string name = Console.ReadLine();

Console.Write("Введите ваш язык: ");
string lan = Console.ReadLine().ToLower();

void SayhelloRU() => Console.WriteLine($"Привет {name}");

void SayhelloEN() => Console.WriteLine($"Hello {name}");

void SayhelloDE() => Console.WriteLine($"Guten Tag {name}");

switch(lan) {
    case "русский": SayhelloRU(); break;
    case "английский": SayhelloEN(); break;
    case "немецкий": SayhelloDE(); break;
    default: Console.WriteLine("Ошибка ввода"); break;
}*/

/*void Game() {
    Console.Write("Введите любимую игру: ");
    string myGame = Console.ReadLine();
    Console.WriteLine($"Ваша любимая  игра: {myGame}");
}

Game();*/


/*void Print(string message) {
    Console.WriteLine(message);
}
Print("Hello");*/

/*void Sum(int x, int y) {
    int res = x + y;
    Console.WriteLine(res);
}
Sum(12, 20);
int x = int.Parse(Console.ReadLine());
int y = int.Parse(Console.ReadLine());

Sum(x, y);*/

/*void PrintPerson(string personname = "Неизвестно", string name, int age, string vuz) {
    Console.WriteLine($"Имя: {name}, возраст: {age}, вуз: {vuz}");
}

PrintPerson(name: "Ника",age: 18, vuz: "Вф волгу");
PrintPerson(vuz: "Вф волгу", age: 18, name: "Ника");*/


/*string GetMassage () {
    return "Hello";
}
int GetNum () {
    return 10;
}

int GetNumm() => 4;

var res = GetMassage();
Console.WriteLine(res);
Console.WriteLine(GetMassage());*/

/*int Sum(int a, int b) => a + b;
Sum(10, 20);
Console.WriteLine(Sum);
Console.WriteLine(Sum(10,30));*/

/*Console.WriteLine("Введите ваш возраст : ");
int age = Convert.ToInt32(Console.ReadLine());*/

/*void Check(int num) {
    if(num < 0) {
        Console.WriteLine("Отрицательное");
        return; 
    }
    Console.WriteLine("Положительное");
   
}
Check(num);*/


/*Random random = new Random();
int num = random.Next(1, 100);
Console.WriteLine(num);*/


/*void ShowWelcomeMessage() => Console.WriteLine("Добро пожаловать на прогноз погоды");
void ShowGoodbyeMessage() => Console.WriteLine("До свидания");

string GetWeather() {
    string[] weather = ["Солнечно", "Пасмурно", "Дождливо", "Снежно", "Ураган"];
    Random random = new();
    int index = random.Next(weather.Length);
    return weather[index];
}

ShowWelcomeMessage();
Console.WriteLine($"Погода на сегодня {GetWeather()}");
ShowGoodbyeMessage();*/

int Factorial(int n) {
    if (n == 1) return 1;
    return n * Factorial(n - 1);
}
Console.WriteLine(Factorial(5));

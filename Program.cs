namespace Midnight_Commander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Application app = new Application();
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor= ConsoleColor.White;
            Console.Clear();
            Console.CursorVisible = false;
            app.Draw();

            while (app.Windows.Count != 0)
            {
                
                ConsoleKeyInfo info = Console.ReadKey(true);
                app.HandleKey(info);


                Console.SetCursorPosition(0, 0);
                app.Draw();

            }
        }
    }
}

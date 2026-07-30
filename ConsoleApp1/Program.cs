

using ConsoleApp1;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;


public class Employer
{
    //protected string job;
    protected decimal salary;
    public decimal Salary
    {
        get { return salary; }
        set
        {
            if (rang == 2 && is_boss == false)
                salary = Math.Round(value * 1.25m, MidpointRounding.AwayFromZero);
            else if (rang == 3 && is_boss == false)
                salary = Math.Round(value * 1.5m, MidpointRounding.AwayFromZero);
            else salary = Math.Round(value, MidpointRounding.AwayFromZero);
        }
    }
    public int coffe_count;
    public int pages_count;
    public int rang;
    public bool is_boss = false;

    public Employer(int emp_rang)
    {
        rang = emp_rang;
    }

    public void boss()
    {
        is_boss = true;
        Salary = Math.Round(salary * 1.5m, MidpointRounding.AwayFromZero);
        coffe_count *= 2;
        pages_count = 0;
    }

}

public class Manager : Employer
{

    public Manager(int emp_rang) : base(emp_rang)
    {
        Salary = 50000m;
        coffe_count = 20;
        pages_count = 200;
    }

}

public class Marketer : Employer
{

    public Marketer(int emp_rang) : base(emp_rang)
    {
        Salary = 40000m;
        coffe_count = 15;
        pages_count = 150;
    }

}
public class Engineer : Employer
{

    public Engineer(int emp_rang) : base(emp_rang)
    {
        Salary = 20000m;
        coffe_count = 5;
        pages_count = 50;
    }

}

public class Analyst : Employer
{

    public Analyst(int emp_rang) : base(emp_rang)
    {
        Salary = 80000m;
        coffe_count = 50;
        pages_count = 5;
    }

}
class Department
{
    public string department_name;
    public int count_emloyers;
    public decimal amount_salary;
    public int amount_coffee;
    public int amount_pages;
    public List<Employer> employers;



}

class Program
{
    public static void Add_emp(List<Employer> department, int rang_employer, string name_employer, bool is_boss)
    {
        Employer employer = new Employer(rang_employer);
        switch (name_employer)
        {
            case "manager": employer = new Manager(rang_employer); break;
            case "marketer": employer = new Marketer(rang_employer); break;
            case "engineer": employer = new Engineer(rang_employer); break;
            case "analyst": employer = new Analyst(rang_employer); break;
        }
        if (is_boss)
            employer.boss();
        department.Add(employer);
    }


    static void Main(string[] args)
    {
        //ввод данных
        List<string> input_data = new List<string>(4);
        for (int j = 0; j < 4; j++)
            input_data.Add(Console.ReadLine());

        //ЗАГОЛОВОК таблицы
        string first_row = "Департамент     Сотрудников     Тугрики     Кофе     Страницы     Тугр./стр.";
        Console.WriteLine(first_row.Length);
        foreach (char j in first_row)
            Console.Write('-');
        Console.WriteLine();


        void department_info(string dep_name, int emp_count, decimal salary, int coffee, int pages)
        {
            var employer_info = new StringBuilder(dep_name);
            int i = employer_info.Length;
            while (i++ < first_row.IndexOf("Сотрудников"))
                employer_info.Append(" ");
            employer_info.Append(emp_count.ToString());
            i = employer_info.Length;
            while (i++ < first_row.IndexOf("Тугрики"))
                employer_info.Append(" ");
            employer_info.Append(salary.ToString(CultureInfo.InvariantCulture));
            i = employer_info.Length;
            while (i++ < first_row.IndexOf("Кофе"))
                employer_info.Append(" ");
            employer_info.Append(coffee.ToString());
            i = employer_info.Length;
            while (i++ < first_row.IndexOf("Страницы"))
                employer_info.Append(" ");
            employer_info.Append(pages.ToString());
            i = employer_info.Length;
            while (i++ < first_row.IndexOf("Тугр./стр."))
                employer_info.Append(" ");
            employer_info.Append(Math.Round(salary / pages, 2, MidpointRounding.AwayFromZero).ToString("0.##", CultureInfo.InvariantCulture));
            Console.WriteLine(employer_info.ToString());


        }



        //создание департаментов
        List<string> departments = new List<string>(4);


        int all_count_emloyers = 0;
        decimal all_amount_salary = 0;
        int all_amount_coffee = 0;
        int all_amount_pages = 0;


        for (int department_num = 0; department_num < 4; department_num++)
        {
            List<Employer> department1 = new List<Employer>();

            string[] line = input_data[department_num].Split('+');
            string depart_name = line[0].Split(' ')[1];
            depart_name = char.ToUpper(depart_name[0]) + depart_name.Substring(1);
            depart_name = depart_name.Remove(depart_name.Length - 1);
            departments.Add(depart_name);
            Regex regex_emp = new Regex(@"(\d+)\*(\w*)(\d)");
            MatchCollection matches = regex_emp.Matches(line[0]);
            foreach (Match match in matches)
            {
                int count_emp = int.Parse(match.Groups[1].Value);
                string name_emp = match.Groups[2].Value;
                int emp_rang = int.Parse(match.Groups[3].Value);
                for (int j = 0; j < count_emp; j++)
                {
                    Add_emp(department1, emp_rang, name_emp, false);
                }

            }

            string boss_line = line[1].Split(' ')[3];
            Regex regex_boss = new Regex(@"(\w*)(\d)");
            MatchCollection boss_matches = regex_boss.Matches(boss_line);
            foreach (Match match in boss_matches)
            {
                string name_emp = match.Groups[1].Value;
                int emp_rang = int.Parse(match.Groups[2].Value);
                Add_emp(department1, emp_rang, name_emp, true);
            }

            string department_name = departments[department_num];
            int count_emloyers = department1.Count;
            decimal amount_salary = 0;
            int amount_coffee = 0;
            int amount_pages = 0;

            foreach (Employer employer1 in department1)
            {
                amount_coffee += employer1.coffe_count;
                amount_pages += employer1.pages_count;
                amount_salary += employer1.Salary;
            }

            all_count_emloyers += count_emloyers;
            all_amount_coffee += amount_coffee;
            all_amount_salary += amount_salary;
            all_amount_pages += amount_pages;

            //создание строки департамента
            department_info(department_name, count_emloyers, amount_salary, amount_coffee, amount_pages);
        }
        foreach (char j in first_row)
            Console.Write('-');
        Console.WriteLine();
        //строка общего отчета
        department_info("Всего", all_count_emloyers, all_amount_salary, all_amount_coffee, all_amount_pages);


    }


}


using ConsoleApp1;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;


public class Employer
{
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
            else salary = value;
            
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

    public void unboss()
    {
        is_boss = false;
        if (this is Manager)
        {
            Salary = 50000m;
            coffe_count = 20;
            pages_count = 200;
        }
        else if(this is Marketer)
        {
            Salary = 40000m;
            coffe_count = 15;
            pages_count = 150;
        }
        else if (this is Engineer)
        {
            Salary = 20000m;
            coffe_count = 5;
            pages_count = 50;
        }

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
    public void update_manager()
    {

        rang++;
        if (is_boss)
            switch (rang)
            {
                case 1: Salary = Math.Round(50000m * 1.5m, MidpointRounding.AwayFromZero); break;
                case 2: Salary = Math.Round(50000m * 1.5m * 1.25m, MidpointRounding.AwayFromZero); break;
                case 3: Salary = Math.Round(50000m * 1.5m * 1.5m, MidpointRounding.AwayFromZero); break;

            }

        else
            Salary = 50000m;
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

    public Department()
    {
        employers = new List<Employer>();
        department_name = "Всего";
    }
    public Department(string info)
    {


        employers = new List<Employer>();
        string[] line = info.Split('+');
        string depart_name = line[0].Split(' ')[1];
        depart_name = char.ToUpper(depart_name[0]) + depart_name.Substring(1);

        department_name = depart_name.Remove(depart_name.Length - 1);

        
        Regex regex_emp = new Regex(@"(\d+)\*(\w*)(\d)");
        MatchCollection matches = regex_emp.Matches(line[0]);
        foreach (Match match in matches)
        {
            int count_emp = int.Parse(match.Groups[1].Value);
            string name_emp = match.Groups[2].Value;
            int emp_rang = int.Parse(match.Groups[3].Value);
            for (int j = 0; j < count_emp; j++)
            {
                Add_emp(emp_rang, name_emp, false);
            }

        }

        string boss_line = line[1].Split(' ')[3];
        Regex regex_boss = new Regex(@"(\w*)(\d)");
        MatchCollection boss_matches = regex_boss.Matches(boss_line);
        foreach (Match match in boss_matches)
        {
            string name_emp = match.Groups[1].Value;
            int emp_rang = int.Parse(match.Groups[2].Value);
            Add_emp(emp_rang, name_emp, true);
        }


    }

    public void Add_emp( int rang_employer, string name_employer, bool is_boss)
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
        employers.Add(employer);
    }

    public void Solution(int s_num)
    {
        switch(s_num)
        {
            case 1:
                {
                    List<Employer> engineers = new List<Employer>();

                    foreach (Employer employer in employers)
                        if (employer is Engineer)
                            engineers.Add(employer);

                    int e_count = (engineers.Count * 4+9)/ 10;
                    //e_count = Math.Round(e_count*0.4);
                    engineers.Sort((e1, e2) => e1.rang.CompareTo(e2.rang));
                    foreach (Employer employer in engineers)
                        if ( !employer.is_boss && e_count > 0)
                        {
                            employers.Remove(employer);
                            e_count--;
                        }             
                    break;
                }
            case 2:
                {
                    List<Employer> analysts = new List<Employer>();
                    Employer new_boss=null;
                    //повышение зп всем аналитикам
                    foreach (Employer employer in employers)
                            if (employer is Analyst)
                                {
                                    
                            if (employer.is_boss)
                            {
                                switch(employer.rang)
                                {
                                    case 1: employer.Salary = Math.Round(110000m * 1.5m, MidpointRounding.AwayFromZero); break;
                                    case 2: employer.Salary = Math.Round(110000m * 1.5m*1.25m, MidpointRounding.AwayFromZero); break;
                                    case 3: employer.Salary = Math.Round(110000m * 1.5m*1.5m, MidpointRounding.AwayFromZero); break;

                                }
                                
                                
                                employer.coffe_count = 75 * 2;
                            }           
                            else
                               { 
                                employer.Salary = 110000m;
                                employer.coffe_count = 75;
                                }
                            
                                if ((new_boss==null || employer.rang > new_boss.rang)&&!employer.is_boss)
                                    new_boss = employer;
                                }
                    foreach (Employer employer in employers)
                        if(employer.is_boss)
                        {
                            if (!(employer is Analyst) && new_boss!=null)
                            {                            
                                new_boss.boss();
                                employer.unboss();
                            }
                        }       
                    break;
                }
            case 3:
                {
                    int count1=0;
                    int count2=0;
                    foreach (Employer employer in employers)
                        if (employer is Manager && employer.rang == 1)
                            count1++;
                        else if (employer is Manager && employer.rang == 2)
                            count2++;
                    count1 = (count1 + 1) / 2;
                    count2 = (count2 + 1) / 2;
                    foreach (Employer employer in employers)
                        if (employer is Manager && employer.rang ==1&&count1>0)
                        {
                            count1--;
                            ((Manager)employer).update_manager();
                        }               
                    else if (employer is Manager && employer.rang == 2 && count2 > 0)
                        {
                            count2--;
                            ((Manager)employer).update_manager();
                        }
                    break;
                }
        }
        
    }


    public void Update_dep()
    {
        count_emloyers = employers.Count;
        foreach (Employer employer1 in employers)
        {
            amount_coffee += employer1.coffe_count;
            amount_pages += employer1.pages_count;
            amount_salary += employer1.Salary;
        }
    }
    public void department_info()
    {
        Update_dep();
        string first_row = "Департамент     Сотрудников     Тугрики     Кофе     Страницы     Тугр./стр.";
        var employer_info = new StringBuilder(department_name);
        int i = employer_info.Length;
        while (i++ < first_row.IndexOf("Сотрудников"))
            employer_info.Append(" ");
        employer_info.Append(count_emloyers.ToString());
        i = employer_info.Length;
        while (i++ < first_row.IndexOf("Тугрики"))
            employer_info.Append(" ");
        employer_info.Append(amount_salary.ToString(CultureInfo.InvariantCulture));
        i = employer_info.Length;
        while (i++ < first_row.IndexOf("Кофе"))
            employer_info.Append(" ");
        employer_info.Append(amount_coffee.ToString());
        i = employer_info.Length;
        while (i++ < first_row.IndexOf("Страницы"))
            employer_info.Append(" ");
        employer_info.Append(amount_pages.ToString());
        i = employer_info.Length;
        while (i++ < first_row.IndexOf("Тугр./стр."))
            employer_info.Append(" ");
        employer_info.Append(Math.Round(amount_salary / amount_pages, 2, MidpointRounding.AwayFromZero).ToString("0.##", CultureInfo.InvariantCulture));
        Console.WriteLine(employer_info.ToString());

    }

}

class Program
{
   
    static void Main(string[] args)
    {
        int solution_num = int.Parse(Console.ReadLine());
        //ввод данных
        List<string> input_data = new List<string>(4);
        for (int j = 0; j < 4; j++)
            input_data.Add(Console.ReadLine());

        //ЗАГОЛОВОК таблицы
        string first_row = "Департамент     Сотрудников     Тугрики     Кофе     Страницы     Тугр./стр.";
        Console.WriteLine(first_row);
        foreach (char j in first_row)
            Console.Write('-');
        Console.WriteLine();

        List<Department> departments= new List<Department>(4);
        Department all_deps=new Department();
        //создание департаментов
        for (int j = 0; j < input_data.Count; j++)
        {
            Department dep =new Department(input_data[j]);
            departments.Add(dep);
            dep.Solution(solution_num);
            all_deps.employers.AddRange(dep.employers);
            dep.department_info();
        }
            

        foreach (char j in first_row)
            Console.Write('-');
        Console.WriteLine();

        //строка общего отчета
        all_deps.department_info();

    }

}
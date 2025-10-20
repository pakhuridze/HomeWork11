using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CustomerManagement
{
	public class Customer
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string IdentityNumber { get; set; }
		public string PhoneNumber { get; set; }
		public string Email { get; set; }
		public int Type { get; set; }
	}

	public class CustomerService
	{
		private readonly string _filePath;

		public CustomerService(string filePath)
		{
			_filePath = filePath;
		}

		public List<Customer> GetAllCustomers()
		{
			return File.ReadAllLines(_filePath)
					   .Skip(1)
					   .Select(line => line.Split(','))
					   .Select(parts => new Customer
					   {
						   Id = int.Parse(parts[0]),
						   Name = parts[1],
						   IdentityNumber = parts[2],
						   PhoneNumber = parts[3],
						   Email = parts[4],
						   Type = int.Parse(parts[5])
					   })
					   .ToList();
		}

		public Customer GetSingleCustomer(int customerId)
		{
			return GetAllCustomers().FirstOrDefault(c => c.Id == customerId);
		}

		public int AddCustomer(Customer model)
		{
			var customers = GetAllCustomers();
			model.Id = customers.Max(c => c.Id) + 1;
			string newLine = $"{model.Id},{model.Name},{model.IdentityNumber},{model.PhoneNumber},{model.Email},{model.Type}";
			File.AppendAllText(_filePath, Environment.NewLine + newLine);
			return model.Id;
		}

		public int UpdateCustomer(Customer model)
		{
			var customers = GetAllCustomers();
			var customer = customers.FirstOrDefault(c => c.Id == model.Id);

			if (customer == null)
				return 0;

			customer.Name = model.Name;
			customer.IdentityNumber = model.IdentityNumber;
			customer.PhoneNumber = model.PhoneNumber;
			customer.Email = model.Email;
			customer.Type = model.Type;

			SaveAll(customers);
			return 1;
		}

		public int DeleteCustomer(int customerId)
		{
			var customers = GetAllCustomers();
			var updated = customers.Where(c => c.Id != customerId).ToList();

			if (customers.Count == updated.Count)
				return 0;

			SaveAll(updated);
			return 1;
		}

		private void SaveAll(List<Customer> customers)
		{
			var lines = new List<string> { "Id,Name,IdentityNumber,PhoneNumber,Email,Type" };
			lines.AddRange(customers.Select(c => $"{c.Id},{c.Name},{c.IdentityNumber},{c.PhoneNumber},{c.Email},{c.Type}"));
			File.WriteAllLines(_filePath, lines);
		}
	}

	internal class Program
	{
		static void Main()
		{
			Console.OutputEncoding = System.Text.Encoding.UTF8;
			Console.InputEncoding = System.Text.Encoding.UTF8;
			string filePath = "Customers.csv";
			var service = new CustomerService(filePath);

			while (true)
			{
				Console.Clear();
				Console.WriteLine("მომხმარებელთა მენეჯმენტი");
				Console.WriteLine("1. მომხმარებლების სია");
				Console.WriteLine("2. მომხმარებლის ნახვა");
				Console.WriteLine("3. ახალი მომხმარებლის დამატება");
				Console.WriteLine("4. მომხმარებლის განახლება");
				Console.WriteLine("5. მომხმარებლის წაშლა");
				Console.WriteLine("0. გასვლა");
				Console.Write("აირჩიეთ: ");
				var choice = Console.ReadLine();

				switch (choice)
				{
					case "1":
						foreach (var c in service.GetAllCustomers())
							Console.WriteLine($"{c.Id}. {c.Name} - {c.Email} ({(c.Type == 0 ? "Physical" : "Legal")})");
						break;

					case "2":
						Console.Write("მიუთითე Id: ");
						int id = int.Parse(Console.ReadLine());
						var customer = service.GetSingleCustomer(id);
						if (customer != null)
							Console.WriteLine($"{customer.Name} | {customer.IdentityNumber} | {customer.PhoneNumber} | {customer.Email}");
						else
							Console.WriteLine("მომხმარებელი ვერ მოიძებნა");
						break;

					case "3":
						var newCustomer = new Customer();
						Console.Write("სახელი: "); newCustomer.Name = Console.ReadLine();
						Console.Write("პირადი ნომერი: "); newCustomer.IdentityNumber = Console.ReadLine();
						Console.Write("ტელეფონი: "); newCustomer.PhoneNumber = Console.ReadLine();
						Console.Write("ელფოსტა: "); newCustomer.Email = Console.ReadLine();
						Console.Write("ტიპი (0=Physical, 1=Legal): "); newCustomer.Type = int.Parse(Console.ReadLine());
						int newId = service.AddCustomer(newCustomer);
						Console.WriteLine($"დამატებულია! ახალი ID: {newId}");
						break;

					case "4":
						Console.Write("შეიყვანე ID რედაქტირებისთვის: ");
						int editId = int.Parse(Console.ReadLine());
						var editModel = service.GetSingleCustomer(editId);
						if (editModel == null)
						{
							Console.WriteLine("მომხმარებელი ვერ მოიძებნა.");
							break;
						}
						Console.Write($"სახელი ({editModel.Name}): "); editModel.Name = Console.ReadLine();
						Console.Write($"პირადი ნომერი ({editModel.IdentityNumber}): "); editModel.IdentityNumber = Console.ReadLine();
						Console.Write($"ტელეფონი ({editModel.PhoneNumber}): "); editModel.PhoneNumber = Console.ReadLine();
						Console.Write($"ელფოსტა ({editModel.Email}): "); editModel.Email = Console.ReadLine();
						Console.Write($"ტიპი ({editModel.Type}): "); editModel.Type = int.Parse(Console.ReadLine());
						service.UpdateCustomer(editModel);
						Console.WriteLine("განახლდა წარმატებით!");
						break;

					case "5":
						Console.Write("შეიყვანე ID წასაშლელად: ");
						int delId = int.Parse(Console.ReadLine());
						int res = service.DeleteCustomer(delId);
						Console.WriteLine(res == 1 ? "წაშლილია!" : "მომხმარებელი ვერ მოიძებნა!");
						break;

					case "0":
						return;

					default:
						Console.WriteLine("არასწორი არჩევანი");
						break;
				}

				Console.WriteLine("\nდააჭირე Enter-ს გასაგრძელებლად...");
				Console.ReadLine();
			}
		}
	}
}

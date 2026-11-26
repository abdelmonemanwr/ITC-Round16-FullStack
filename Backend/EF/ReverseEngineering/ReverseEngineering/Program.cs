using Microsoft.EntityFrameworkCore;
using ReverseEngineering.Models;
using System.ComponentModel;

DepiContext db = new DepiContext();

//IEnumerable<Student> query = db.Students.Where(s => s.St_Id > 5);
//query = query.Where(s => s.Dept_Id > 10);
//Console.WriteLine(query);


//var student = db.Students.FirstOrDefault(s => s.St_Id == 1);
//if(student is not null && student.IsDeleted == false)
//{
//    student.IsDeleted = true;
//    await db.SaveChangesAsync();
//}

//var query = db.Students.IgnoreQueryFilters().ToList();
//foreach (var s in query)
//{
//    Console.WriteLine(s);
//}

// parent p = new child()


await using var transaction = await db.Database.BeginTransactionAsync();

try
{

	var dept = new Department() { Dept_Name = "DotNet", Dept_Desc = "Fullstack .net dept", Dept_Location = "Tanta" };
	await db.Departments.AddAsync(dept);
	await db.SaveChangesAsync();

	var student = new Student()
	{
		St_Fname = "ahmed",
		St_Lname = "mohamed",
		Dept_Id = dept.Dept_Id,
		St_Age = 20,
		St_Address = "Tanta"
	};
	await db.Students.AddAsync(student);
	await transaction.CommitAsync();
}
catch (Exception)
{
	await transaction.RollbackAsync();
	throw;
}
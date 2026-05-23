namespace API.Entities;

public class AppUser
{
    public required string Id { get; set; } =  Guid.NewGuid().ToString();
    public required string DisplayName { get; set; }
    public required string Email { get; set; }
    
    //Entity Framework= transforma din cod C# in comenzi SQL care updateaza tabelele din data base
    //ORM=Object Relational Mapper(ORM)
    //SQLite
    //Linq Queries DbContext.Users.Add(new User{Id=4, Name=John})=> INSERT INTO USERS(ID,NAME),VALUES(4,JOHN)
    //SQLite=> foarte portabil, contine tot in database=> Database
    //Cod C#->SqLite Provider=>SQL comanda
    //EF:Ne lasa sa avem diverse query-uri folosind Linq
    //Ne lasa sa vedem schimbarile
    //Salveaza si modifica baza de date
    //Concurrency=
    //Transactions
    //Caching: cele mai repetat acesate queriuri raman salvate 
    //Are conventii: gen Id
    //Ne ofera migratii
}
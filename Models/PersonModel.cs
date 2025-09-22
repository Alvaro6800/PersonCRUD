namespace PersonCRUD.Models;

public class Person
{
    public Person(string name)
    {
        // Esse Guid.NewGuid() gera um identificador unico que é gerado antes de ser encaminhado para o BD
        // Podendo assim utilizar ele para alguma consulta e etc
        Id = Guid.NewGuid();
        Name = name;
    }
    public Guid Id { get; init; }
    public string Name { get; private set; }

    public void ChangeName(string name)
    {
        Name = name;
    }

    public void SetInactive()
    {
        Name = "Desativado";
    }

}
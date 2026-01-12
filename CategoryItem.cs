public class CategoryItem
{
    public int Id { get; set; }
    public string Name { get; set; }

    public CategoryItem(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return Name; // สำคัญ! ComboBox จะโชว์ชื่อหมวดหมู่
    }
}

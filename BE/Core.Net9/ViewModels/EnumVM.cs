namespace Core.Net9.ViewModels
{
    public class EnumVM
    {
        public EnumVM(){}

        public EnumVM(string id, string name)
        {
            Id = id;
            Name = name;
        }

        public string Id { get; set; }

        public string Name { get; set; }
    }
}
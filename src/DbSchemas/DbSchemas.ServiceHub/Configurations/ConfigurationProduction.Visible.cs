namespace DbSchemas.ServiceHub.Configurations;

public partial class ConfigurationProduction : IConfigs
{
    public virtual DirectoryInfo ProgramDataFolder => new(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DbSchemas"));

    public virtual FileInfo DatabaseFile => new(Path.Combine(ProgramDataFolder.FullName, "DbSchemas-Data.db"));

    public virtual FileInfo DatabaseTemplateFile => new(@"C:\xampp\htdocs\files\DbSchemas\src\DbSchemas\DbSchemas.Assets\DbSchemas-Data.db");

    public virtual FileInfo GuiFile => new(@"C:\xampp\htdocs\files\DbSchemas\src\DbSchemas\DbSchemas.WpfGui\bin\Debug\net8.0-windows7.0\DbSchemas.WpfGui.exe");

    public virtual bool IsProduction => true;
}

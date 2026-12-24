// Exercise 16.5: configuration exceptions
string[] settings = ["port=8080", "timeout=thirty", "retries=99999999999", "name=library"];
string[] keys = ["port", "timeout", "retries", "host", "level"];

foreach (string key in keys)
{
    try
    {
        Console.WriteLine($"{key} = {Config.GetInt(settings, key)}");
    }
    catch (MissingSettingException e) when (e.Key == "level")
    {
        Console.WriteLine($"{key} = 1 (default, the setting is missing)");
    }
    catch (MissingSettingException e)
    {
        Console.WriteLine($"{key}: {e.Message}");
    }
    catch (InvalidSettingException e)
    {
        Console.WriteLine($"{key}: {e.Message}");
        Console.WriteLine($"  cause: {e.InnerException?.GetType().Name}: {e.InnerException?.Message}");
    }
}

class ConfigException : Exception
{
    public ConfigException() { }
    public ConfigException(string? message) : base(message) { }
    public ConfigException(string? message, Exception? innerException) : base(message, innerException) { }
}

class MissingSettingException : ConfigException
{
    public MissingSettingException(string key) : base($"The setting '{key}' is missing.") => Key = key;

    public string Key { get; }
}

class InvalidSettingException : ConfigException
{
    public InvalidSettingException(string key, string value, Exception innerException)
        : base($"The setting '{key}' has the invalid value '{value}'.", innerException)
    {
        Key = key;
        Value = value;
    }

    public string Key { get; }
    public string Value { get; }
}

class Config
{
    public static int GetInt(string[] lines, string key)
    {
        foreach (string line in lines)
        {
            int equals = line.IndexOf('=');
            if (equals > 0 && line[..equals] == key)
            {
                string value = line[(equals + 1)..];
                try
                {
                    return int.Parse(value);
                }
                catch (Exception e) when (e is FormatException or OverflowException)
                {
                    throw new InvalidSettingException(key, value, e);
                }
            }
        }
        throw new MissingSettingException(key);
    }
}

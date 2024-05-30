namespace Breakout.Level.LevelParser;


/// <summary>
/// A delegate for validating data. 
/// </summary>
/// <param name="data">The data to be validated.</param>
/// <returns>A boolean indicating whether the read data is valid.</returns>
public delegate bool ValidatorDelegate(string data);

/// <summary>
/// Interface for mapping data to a dictionary.
/// </summary>
public interface IMapper {
    /// <summary>
    /// Maps the data to a dictionary using the specified key to split and a validator delegate.
    /// </summary>
    /// <param name="data">The data to be mapped.</param>
    /// <param name="keyToSplit">The key used to split the data.</param>
    /// <param name="validator">The validator delegate used to validate the data.</param>
    /// <returns>A dictionary containing the mapped data.</returns>
    Dictionary<string, string> MapDataToDict(IEnumerable<string> data, string keyToSplit, ValidatorDelegate validator);
}
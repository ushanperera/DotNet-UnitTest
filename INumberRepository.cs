public interface INumberRepository
{
    List<int> GetNumbers();
}

public class NumberService
{
    private readonly INumberRepository _repository;

    public NumberService(INumberRepository repository)
    {
        _repository = repository;
    }

    public int SumFirstTwoNumbers()
    {
        var numbers = _repository.GetNumbers();
        if (numbers.Count < 2) return 0;
        return numbers[0] + numbers[1];
    }
}

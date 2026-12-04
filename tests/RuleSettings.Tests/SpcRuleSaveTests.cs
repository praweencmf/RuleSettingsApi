using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;

namespace RuleSettings.Tests;

public class SpcRuleSaveTests
{
    [Fact]
    public async Task CreateAndUpdateReturnThePersistedAggregate()
    {
        var store = new Store();
        var mapper = new MapperConfiguration(c => c.AddProfile<SpcRuleSettingsProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var service = new SpcRuleService(store, store, store, store, store, null!, store, mapper, store);
        var request = new SpcRuleRequest
        {
            Name = "Test", CheckType = RuleTypeNames.SpcGroup, Facility = "Facility",
            ProdLevel = "Level", CheckFreq = 24, Criteria = "OR", Products = new() { "A", "B" }
        };

        var created = await service.CreateAsync(request);
        Assert.Equal(17, created.RuleTypeId);
        Assert.Equal(store.SavedDate, created.UpdateDate);
        Assert.Equal("B", created.Product);
        Assert.Equal(new[] { "A", "B" }, created.Products);

        request.CheckType = RuleTypeNames.SpcReference;
        request.Products.Clear();
        request.Product = "C";
        request.SeriesProducts = new() { "D", "E" };
        var updated = await service.UpdateAsync(created.Id, request);
        Assert.Equal(18, updated.RuleTypeId);
        Assert.Equal(store.SavedDate, updated.UpdateDate);
        Assert.Equal("C", updated.Product);
        Assert.Equal(new[] { "C" }, updated.Products);
        Assert.Equal(new[] { "D", "E" }, updated.SeriesProducts);

        var fromList = Assert.Single(await service.GetAllAsync());
        Assert.Equal(updated.RuleTypeId, fromList.RuleTypeId);
        Assert.Equal(updated.UpdateDate, fromList.UpdateDate);
        Assert.Equal(updated.Products, fromList.Products);
        Assert.Equal(updated.SeriesProducts, fromList.SeriesProducts);
    }

    private sealed class Store : IRuleMasterRepository, IRuleGroupRepository, IRuleDefinitionRepository,
        IRuleTypeRepository, IRuleParameterRepository, IUnitOfWork, ICurrentUser
    {
        private readonly List<RuleMaster> _masters = new();
        private readonly List<RuleGroup> _groups = new();
        private readonly List<RuleDefinition> _definitions = new();
        private readonly List<RuleType> _types = new()
        {
            new() { Id = 17, Name = RuleTypeNames.SpcGroup },
            new() { Id = 18, Name = RuleTypeNames.SpcReference }
        };
        private readonly List<RuleParameter> _parameters = new()
        {
            new() { Id = 1, Name = RuleParameterNames.Facility },
            new() { Id = 2, Name = RuleParameterNames.ProdLevel },
            new() { Id = 3, Name = RuleParameterNames.CheckFreq },
            new() { Id = 4, Name = RuleParameterNames.Product },
            new() { Id = 5, Name = RuleParameterNames.SeriesProduct }
        };
        private int _nextId = 1;
        public DateTime SavedDate { get; } = new(2026, 1, 2, 3, 4, 5);
        public string UserId => "tester";
        public IReadOnlyCollection<string> Groups => Array.Empty<string>();
        public IReadOnlyCollection<string> Roles => Array.Empty<string>();
        public IReadOnlyCollection<string> MenuKeys => Array.Empty<string>();

        Task<List<RuleMaster>> IRuleMasterRepository.GetAllAsync() => Task.FromResult(_masters.ToList());
        public Task<RuleMaster?> GetByIdAsync(int id) => Task.FromResult(_masters.FirstOrDefault(x => x.Id == id));
        public Task<List<RuleMaster>> GetByNameAsync(string name) =>
            Task.FromResult(_masters.Where(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)).ToList());
        public Task<int> AddAsync(RuleMaster master)
        {
            master.Id = _nextId++;
            master.UpdateBy = master.CreateBy;
            master.UpdateDate = SavedDate;
            _masters.Add(master);
            return Task.FromResult(master.Id);
        }
        public Task UpdateAsync(RuleMaster master)
        {
            var existing = _masters.Single(x => x.Id == master.Id);
            existing.Name = master.Name;
            existing.TypeId = master.TypeId;
            existing.UpdateBy = master.UpdateBy;
            existing.UpdateDate = SavedDate;
            return Task.CompletedTask;
        }
        Task IRuleMasterRepository.DeleteAsync(int id, string deleteBy) => throw new NotSupportedException();

        Task<List<RuleGroup>> IRuleGroupRepository.GetAllAsync() => Task.FromResult(_groups.ToList());
        public Task<List<RuleGroup>> GetByMasterIdAsync(int masterId) =>
            Task.FromResult(_groups.Where(x => x.MasterId == masterId).ToList());
        public Task<int> AddAsync(RuleGroup group)
        {
            group.Id = _nextId++;
            _groups.Add(group);
            return Task.FromResult(group.Id);
        }
        Task IRuleGroupRepository.DeleteAsync(int id, string deleteBy)
        {
            _groups.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }

        Task<List<RuleDefinition>> IRuleDefinitionRepository.GetAllAsync() => Task.FromResult(_definitions.ToList());
        public Task<List<RuleDefinition>> GetByGroupIdAsync(int groupId) =>
            Task.FromResult(_definitions.Where(x => x.GroupId == groupId).ToList());
        public Task<List<RuleDefinition>> GetByParameterIdAsync(int parameterId) =>
            Task.FromResult(_definitions.Where(x => x.ParameterId == parameterId).ToList());
        public Task<int> AddAsync(RuleDefinition definition)
        {
            definition.Id = _nextId++;
            _definitions.Add(definition);
            return Task.FromResult(definition.Id);
        }
        Task IRuleDefinitionRepository.DeleteAsync(int id, string deleteBy)
        {
            _definitions.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }

        Task<List<RuleType>> IRuleTypeRepository.GetAllAsync() => Task.FromResult(_types.ToList());
        Task<List<RuleParameter>> IRuleParameterRepository.GetAllAsync() => Task.FromResult(_parameters.ToList());
        Task<List<RuleParameter>> IRuleParameterRepository.GetByNameAsync(string name) =>
            Task.FromResult(_parameters.Where(x => x.Name == name).ToList());
        public Task ExecuteInTransactionAsync(Func<Task> work) => work();
    }
}

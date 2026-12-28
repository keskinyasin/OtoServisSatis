using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using System.Linq.Expressions;

namespace OtoServisSatis.Tests.Sahte
{
    /// <summary>Veritabanı yerine bellekteki bir listeyi kullanır, böylece testler SQL Server istemez.</summary>
    public class SahteServis<T> : IService<T> where T : class, IEntity, new()
    {
        public List<T> Kayitlar { get; } = new();
        public int KayitSayaci { get; private set; }
        public Exception? KayitHatasi { get; set; }

        public SahteServis(params T[] kayitlar) => Kayitlar.AddRange(kayitlar);

        public List<T> GetAll() => Kayitlar.ToList();
        public List<T> GetAll(Expression<Func<T, bool>> expression) => Kayitlar.Where(expression.Compile()).ToList();
        public T Get(Expression<Func<T, bool>> expression) => Kayitlar.FirstOrDefault(expression.Compile())!;
        public T Find(int id) => Kayitlar.FirstOrDefault(k => k.Id == id)!;
        public void Add(T entity)
        {
            entity.Id = Kayitlar.Count == 0 ? 1 : Kayitlar.Max(k => k.Id) + 1;
            Kayitlar.Add(entity);
        }
        public void Update(T entity) => Kayitlar[Kayitlar.FindIndex(k => k.Id == entity.Id)] = entity;
        public void Delete(T entity) => Kayitlar.RemoveAll(k => k.Id == entity.Id);
        public int Save() => KayitHatasi is null ? ++KayitSayaci : throw KayitHatasi;

        public Task<T> FindAsync(int id) => Task.FromResult(Find(id));
        public Task<T> GetAsync(Expression<Func<T, bool>> expression) => Task.FromResult(Get(expression));
        public Task<List<T>> GetAllAsync() => Task.FromResult(GetAll());
        public Task<List<T>> GetAllAsync(Expression<Func<T, bool>> expression) => Task.FromResult(GetAll(expression));
        public Task AddAsync(T entity)
        {
            Add(entity);
            return Task.CompletedTask;
        }
        public Task<int> SaveAsync() => Task.FromResult(Save());
    }

    public class SahteAracServisi : SahteServis<Arac>, ICarService
    {
        public SahteAracServisi(params Arac[] araclar) : base(araclar) { }

        public Task<List<Arac>> GetCustomCarList() => GetAllAsync();
        public Task<List<Arac>> GetCustomCarList(Expression<Func<Arac, bool>> expression) => GetAllAsync(expression);
        public Task<Arac> GetCustomCar(int id) => FindAsync(id);
    }

    public class SahteKullaniciServisi : SahteServis<Kullanici>, IUserService
    {
        public Task<List<Kullanici>> GetCustomList() => GetAllAsync();
        public Task<List<Kullanici>> GetCustomList(Expression<Func<Kullanici, bool>> expression) => GetAllAsync(expression);
    }
}

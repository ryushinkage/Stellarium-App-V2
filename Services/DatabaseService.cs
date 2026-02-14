using System;
using System.Collections.Generic;
using System.Linq; // Нужен для OrderBy
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // <--- САМЫЙ ВАЖНЫЙ USING (для Include, ToListAsync, AsNoTracking)
using AstroDB.Data;
using AstroDB.Models;

namespace AstroDB.Services;

public class DatabaseService
{
    private readonly AppDbContext _context;

    public DatabaseService()
    {
        _context = new AppDbContext();
    }


    
    public async Task<List<AstroObject>> GetAllObjectsAsync()
    {
        return await _context.AstroObjects
            .AsNoTracking() // Читаем без отслеживания (быстрее)
            .Include(x => x.Constellation) // Подгружаем данные из таблицы Constellations
            .Include(x => x.ObjectType) // Подгружаем тип
            .Include(x => x.StarColor) // Подгружаем цвет
            .ToListAsync();
    }
    
    public async Task<List<AstroObject>> SearchObjectsAsync(string searchText)
    {
        var query = _context.AstroObjects
            .AsNoTracking()
            .Include(x => x.Constellation)
            .Include(x => x.ObjectType)
            .Include(x => x.StarColor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            // Приводим к нижнему регистру для поиска без учета регистра
            searchText = searchText.ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(searchText));
        }

        return await query.ToListAsync();
    }


    public async Task<List<Constellation>> GetConstellationsAsync()
    {
        return await _context.Constellations
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Constellation> AddConstellationAsync(string name)
    {
        // 1. Проверяем, нет ли такого уже (регистр не важен)
        var existing = await _context.Constellations
            .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());

        if (existing != null) return existing; // Если есть - возвращаем его

        // 2. Создаем новое
        var newConstellation = new Constellation { Name = name };
        _context.Constellations.Add(newConstellation);
        await _context.SaveChangesAsync();

        return newConstellation;
    }

    // Получить список типов объектов
    public async Task<List<ObjectType>> GetObjectTypesAsync()
    {
        return await _context.ObjectTypes
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    // Получить список цветов звезд
    public async Task<List<StarColor>> GetStarColorsAsync()
    {
        return await _context.StarColors
            .AsNoTracking()
            .OrderBy(c => c.ColorName)
            .ToListAsync();
    }

    // Добавить новый объект в базу
    public async Task AddAstroObjectAsync(AstroObject newObj)
    {
        // Добавляем в контекст
        _context.AstroObjects.Add(newObj);


        await _context.SaveChangesAsync();
    }


    public async Task UpdateAstroObjectAsync(AstroObject star)
    {

        var existingStar = await _context.AstroObjects.FindAsync(star.Id);

        if (existingStar != null)
        {
            existingStar.Name = star.Name;
            existingStar.Brightness = star.Brightness;
            existingStar.Distance = star.Distance;
            existingStar.RightAscension = star.RightAscension;
            existingStar.Declination = star.Declination;
            
            existingStar.ConstellationId = star.ConstellationId;
            existingStar.ObjectTypeId = star.ObjectTypeId;
            existingStar.StarColorId = star.StarColorId;

            // 4. Зберігаємо зміни
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<AstroObject>> GetAstroObjectsAsync()
    {
        return await _context.AstroObjects
            .Include(a => a.Constellation) // подгружаем имя созвездия
            .Include(a => a.ObjectType) // подгружаем тип
            .Include(a => a.StarColor) // подгружаем цвет
            .ToListAsync();
    }

    // удалить объект
    public async Task DeleteAstroObjectAsync(AstroObject? itemToDelete)
    {
        if (itemToDelete == null) return;

        // Удаляем
        _context.AstroObjects.Remove(itemToDelete);

        // Сохраняем изменения (генерирует DELETE SQL)
        await _context.SaveChangesAsync();
    }

    // сохранить любые другие изменения (если редактировали существующий объект)
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task UpdateWishlistNoteAsync(int entryId, string newNote)
    {
        var entry = await _context.WishlistEntries.FindAsync(entryId);
        if (entry != null)
        {
            entry.Notes = newNote;
            // Помечаем, что поле Notes изменилось
            _context.Entry(entry).Property(x => x.Notes).IsModified = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<WishlistEntry>> GetWishlistAsync()
    {
        return await _context.WishlistEntries
            .AsNoTracking()
            .Include(w => w.AstroObject)
            .ThenInclude(a => a!.Constellation)
            .Include(w => w.AstroObject)
            .ThenInclude(a => a!.ObjectType)
            .Include(w => w.AstroObject)
            .ThenInclude(a => a!.StarColor)
            .OrderByDescending(w => w.AddedDate)
            .ToListAsync();
    }


// 2. Добавить в вишлист
    public async Task AddToWishlistAsync(int astroObjectId, string note = "")
    {
        // Проверка на дубликаты (чтобы не добавлять дважды)
        var exists = await _context.WishlistEntries
            .AnyAsync(w => w.AstroObjectId == astroObjectId && !w.IsObserved);

        if (exists) return; // Уже есть

        var entry = new WishlistEntry
        {
            AstroObjectId = astroObjectId,
            Notes = note
        };

        _context.WishlistEntries.Add(entry);
        await _context.SaveChangesAsync();
    }

// 3. Отметить как "Просмотрено" (или удалить)
    public async Task ToggleWishlistStatusAsync(int entryId, bool isObserved)
    {
        var entry = await _context.WishlistEntries.FindAsync(entryId);
        if (entry != null)
        {
            entry.IsObserved = isObserved;
            await _context.SaveChangesAsync();
        }
    }
    
    public async Task<List<AstroObject>> GetFilteredObjectsAsync(string? searchText, Constellation? constellation, ObjectType? type)
    {
        IQueryable<AstroObject> query = _context.AstroObjects
            .AsNoTracking()
            .Include(a => a.Constellation)
            .Include(a => a.ObjectType)
            .Include(a => a.StarColor);

        if (!string.IsNullOrWhiteSpace(searchText))
            query = query.Where(a => a.Name.ToLower().Contains(searchText.ToLower()));

        if (constellation != null)
            query = query.Where(a => a.ConstellationId == constellation.Id);

        if (type != null)
            query = query.Where(a => a.ObjectTypeId == type.Id);

        return await query.OrderBy(a => a.Name).ToListAsync();
    }
    
// 4. Удалить из списка
    public async Task RemoveFromWishlistAsync(WishlistEntry? entry)
    {
        if (entry == null) return;

        _context.WishlistEntries.Remove(entry!); // 👈 Исправлено (добавлен !)
        await _context.SaveChangesAsync();
    }
}
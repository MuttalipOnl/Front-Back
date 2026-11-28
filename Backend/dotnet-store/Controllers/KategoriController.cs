using dotnet_store.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Controllers;

[Authorize(Roles = "Admin")]
public class KategoriController:Controller
{

    private readonly DataContext _context;
    public KategoriController(DataContext context)
    {
        _context = context;
    }

    public ActionResult Index()
    {
        var kategoriler = _context.Kategoriler.Select(i => new KategoriGetModel
        {
             Id = i.Id,
             KategoriAdi = i.KategoriAdi,
             Url = i.Url,
             UrunSayisi = i.Uruns.Count
        }).ToList();
        return View(kategoriler);
    }

    [HttpGet] // Boş form getiren Get metodu
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost] 
    public ActionResult Create(KategoriCreateMdoel model)
    {
        if (ModelState.IsValid)
        {
            var entity = new Kategori
            {
                KategoriAdi = model.KategoriAdi,
                Url = model.Url
            };

            _context.Kategoriler.Add(entity);
            _context.SaveChanges(); // Yaptığın değişiklikler veri tabanına aktarılıyor.

            return RedirectToAction("Index");
         }

         return View();
    }

    public ActionResult Edit(int id)
    {
        var entity = _context.Kategoriler.Select(i => new KategoriEditMdoel
        {
            Id = i.Id,
            KategoriAdi = i.KategoriAdi,
            Url = i.Url
        }).FirstOrDefault(i => i.Id == id);
        return View(entity);
    }

    [HttpPost]
    public ActionResult Edit(int id, KategoriEditMdoel model)
    {
        if(id != model.Id)
        {
            return RedirectToAction("Index");
        }

        if (ModelState.IsValid)
        {
            
        
        var entity = _context.Kategoriler.FirstOrDefault(i => i.Id == model.Id);
        if(entity != null)
        {
            entity.KategoriAdi = model.KategoriAdi;
            entity.Url = model.Url;
            _context.SaveChanges();

            TempData["Mesaj"] = $"{entity.KategoriAdi} kategorisi güncellendi";

            return RedirectToAction("Index");
        }
        }
        
        return View();
    }

    public ActionResult Delete(int? id)
    {
        if(id == null)
        {
            return RedirectToAction("Index");
        }
        var entity = _context.Kategoriler.FirstOrDefault(i => i.Id == id);

        if (entity != null)
        {
           return View(entity);

            
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public ActionResult DeleteConfirm(int? id)
    {
        if(id == null)
        {
            return RedirectToAction("Index");
        }
        var entity = _context.Kategoriler.FirstOrDefault(i => i.Id == id);

        if (entity != null)
        {
            _context.Kategoriler.Remove(entity);
            _context.SaveChanges();

            TempData["Mesaj"] = $"{entity.KategoriAdi} kategorisi silindi";

            
        }
        return RedirectToAction("Index");
    }
    
}
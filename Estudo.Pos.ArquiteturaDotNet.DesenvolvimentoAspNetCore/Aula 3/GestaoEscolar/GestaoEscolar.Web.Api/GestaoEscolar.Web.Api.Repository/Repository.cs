using System;
using System.Collections.Generic;
using System.Linq;

namespace GestaoEscolar.Web.Api.Repository
{
    public abstract class Repository<TModel> where TModel : Model.Model
    {
        protected GestaoEscolarDB Db { get; set; }
        protected List<TModel> DbSet { get; set; }
        protected Repository(GestaoEscolarDB db)
        {
            this.Db = db;
            DbSet = Db.Set<TModel>();
        }

        public virtual TModel Insert(TModel obj)
        {
            DbSet.Add(obj);
            long index = DbSet.IndexOf(obj);
            index++;
            obj.Id = index;
            return obj;
        }

        public virtual TModel Update(long id,TModel obj)
        {
            var model = DbSet.FirstOrDefault(x => x.Id == id);
            var index = DbSet.IndexOf(model);

            obj.Id = id;
            DbSet[index] = obj;
            return obj;
        }

        public virtual void Delete(long id)
        {
            var model = DbSet.FirstOrDefault(x => x.Id == id);
            DbSet.Remove(model);
        }
     
        public virtual TModel Find(long id)
        {
            var model = DbSet.FirstOrDefault(x => x.Id == id);
            return model;
        }

        public virtual TModel[] FindAll()
        {
            return DbSet.ToArray();
        }
    }
}



using System;
using GestaoEscolar.Web.Api.Model;
using GestaoEscolar.Web.Api.Repository;

namespace GestaoEscolar.Web.Api.Service{
    public abstract class CRUDService<TModel> : Service<TModel> 
    where TModel : Model.Model
    {
        public CRUDService(Repository<TModel> Repository) : base(Repository)
        {
        }   

        public virtual TModel Add(TModel obj)
        {
            var result = Repository.Insert(obj);
            return result;
        }

        public virtual TModel Replace(long id,TModel obj)
        {
            var result = Repository.Update(id,obj);
            return result;
        }

        public virtual void Remove(long id)
        {
            Repository.Delete(id);
        }

        public virtual TModel Single(long id)
        {
            var result= Repository.Find(id);
            return result;
        }

        public virtual TModel[] All()
        {
            var result= Repository.FindAll();
            return result;
        }
    }

}

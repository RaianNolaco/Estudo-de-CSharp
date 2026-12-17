using System;

namespace GestaoEscolar.Web.Api.Repository
{
    public abstract class Repository<TModel> where TModel : Model.Model
    {
        public virtual TModel Insert(TModel obj)
        {
            return null;
        }

        public virtual TModel Update(long id,TModel obj)
        {
            return null;
        }

        public virtual void Delete(long id)
        {
            
        }
     
        public virtual TModel Find(long id)
        {
            return null;
        }

        public virtual TModel[] FindAll()
        {
            return null;
        }
        
    }
}



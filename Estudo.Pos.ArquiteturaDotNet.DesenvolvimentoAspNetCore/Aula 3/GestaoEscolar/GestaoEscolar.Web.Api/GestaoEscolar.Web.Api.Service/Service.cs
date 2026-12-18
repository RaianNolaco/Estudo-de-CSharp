using System;
using GestaoEscolar.Web.Api.Model;
using GestaoEscolar.Web.Api.Repository;

namespace GestaoEscolar.Web.Api.Service
{
    public abstract class Service<TModel>where TModel : Model.Model
    {
   

        public Repository<TModel> Repository { get; set; }

        protected Service(Repository<TModel> Repository)
        {
            this.Repository = Repository;
        }
    }
}

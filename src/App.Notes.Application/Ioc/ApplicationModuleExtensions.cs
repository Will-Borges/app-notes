using App.Notes.Application.Services.Auth;
using App.Notes.Application.UseCases.Notes.Base.Create;
using App.Notes.Application.UseCases.Notes.Base.Delete;
using App.Notes.Application.UseCases.Notes.Base.Search;
using App.Notes.Application.UseCases.Notes.Base.Update;
using App.Notes.Application.UseCases.Notes.SearchListNotes;
using App.Notes.Application.UseCases.Notes.ToggleFavorite;
using Microsoft.Extensions.DependencyInjection;

namespace App.Notes.Application.Ioc
{
    public static class ApplicationModuleExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ICreateNote, CreateNote>();
            services.AddScoped<IDeleteNote, DeleteNote>();
            services.AddScoped<ISearchNote, SearchNote>();
            services.AddScoped<IUpdateNote, UpdateNote>();
            services.AddScoped<IListNotes, ListNotes>();
            services.AddScoped<IToggleFavorite, ToggleFavorite>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();

            return services;
        }
    }
}

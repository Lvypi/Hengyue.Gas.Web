using AutoMapper;
using HengYue.Gas.Web.Books;

namespace HengYue.Gas.Web.Blazor.Client;

public class WebBlazorAutoMapperProfile : Profile
{
    public WebBlazorAutoMapperProfile()
    {
        CreateMap<BookDto, CreateUpdateBookDto>();
        
        //Define your AutoMapper configuration here for the Blazor project.
    }
}

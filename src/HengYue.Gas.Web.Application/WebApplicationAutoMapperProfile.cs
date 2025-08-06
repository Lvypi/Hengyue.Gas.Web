using AutoMapper;
using HengYue.Gas.Web.Books;

namespace HengYue.Gas.Web;

public class WebApplicationAutoMapperProfile : Profile
{
    public WebApplicationAutoMapperProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateUpdateBookDto, Book>();
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
    }
}

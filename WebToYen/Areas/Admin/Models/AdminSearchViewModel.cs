using WebToYen.Models;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace WebToYen.Areas.Admin.Models
{
    public class AdminSearchViewModel
    {
        public List<AppUser> Users { get; set; } = new List<AppUser>();
        public List<IdentityRole> Roles { get; set; } = new List<IdentityRole>();
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<CustomerReview> CustomerReviews { get; set; } = new List<CustomerReview>();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public List<Promotion> Promotions { get; set; } = new List<Promotion>();
        public List<Subscriber> Subscribers { get; set; } = new List<Subscriber>();
        public List<Contact> Contacts { get; set; } = new List<Contact>();
        public List<Banner> Banners { get; set; } = new List<Banner>();
        public List<Shipping> Shippings { get; set; } = new List<Shipping>();
        public List<FooterLink> FooterLinks { get; set; } = new List<FooterLink>();
        public List<Article> Articles { get; set; } = new List<Article>();
    }
}


using GestionEventiMagazzino.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionEventiMagazzino.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<EventoMagazzino> Events { get; set; }
        public DbSet<StatoEvento> StatiEventi { get; set; }

        public DbSet<Vettore> Vettori { get; set; }
        public DbSet<Descrizione> Descrizioni { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relazione User -> Eventi
            modelBuilder.Entity<EventoMagazzino>()
                .HasOne(e => e.utente)
                .WithMany()
                .HasForeignKey(e => e.username)
                .OnDelete(DeleteBehavior.Restrict);

            // Relazione StatoEvento -> Eventi
            modelBuilder.Entity<EventoMagazzino>()
                .HasOne(e => e.statoDettaglio)
                .WithMany()
                .HasForeignKey(e => e.stato)
                .OnDelete(DeleteBehavior.Restrict);

            // Relazione Vettore -> Eventi
            modelBuilder.Entity<EventoMagazzino>()
                .HasOne(e => e.vettoreDettaglio)
                .WithMany()
                .HasForeignKey(e => e.vettoreID)
                .OnDelete(DeleteBehavior.Restrict);

            // Relazione Descrizione -> Eventi
            modelBuilder.Entity<EventoMagazzino>()
                .HasOne(e => e.descrizioneDettaglio)
                .WithMany()
                .HasForeignKey(e => e.descrizioneID)
                .OnDelete(DeleteBehavior.Restrict);

            // Inserimento degli stati iniziali
            modelBuilder.Entity<StatoEvento>().HasData(
                new StatoEvento
                {
                    statEvent = "IN CORSO",
                    descrEvento = "Evento in corso"
                },
                new StatoEvento
                {
                    statEvent = "SOSPESO",
                    descrEvento = "Evento sospeso"
                },
                new StatoEvento
                {
                    statEvent = "CANCELLATO",
                    descrEvento = "Evento cancellato"
                },
                new StatoEvento
                {
                    statEvent = "CHIUSO",
                    descrEvento = "Evento concluso"
                }
            );
        }
    }
}

using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;


namespace Examen.Infrastructure.Repository
{
    public class MachineRepository : IMachineRepository
    {
        private readonly AsteelFlash _context;

        public MachineRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterMachine(MachineDePose machine)
        {
            _context.MachineDePoses.Add(machine );
            await _context.SaveChangesAsync();
        }

        public async Task SaveMachine()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<MachineDePose>> GetAllMachineByRefProduit(string refProduit)
        {
            return await _context.MachineDePoses
                .Where(m => m.RefProduit == refProduit)
                .ToListAsync();
        }

        //pr le B.Office 
        public async Task<MachineDePoseResponse?> GetMachineDePoseAvecNomByRefAsync(string refProduit)
        {
            return await _context.MachineDePoses
                .Include(m => m.User)
                .Where(m => m.RefProduit == refProduit)
                .Select(m => new MachineDePoseResponse(
                    m.Horaire,
                    m.Tracabilite,
                    m.UserMatricule,
                    m.RefProduit,
                    m.User.Nom + " " + m.User.Prenom
                ))
                .FirstOrDefaultAsync();
        }


        public async Task<bool> EstCompletMachineDePoses(string refProduit)
        {
            return await _context.MachineDePoses.AnyAsync(a => a.RefProduit == refProduit);
        }

    }
}

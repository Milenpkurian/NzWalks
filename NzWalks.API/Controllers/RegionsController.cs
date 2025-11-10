using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NzWalks.API.Data;
using NzWalks.API.Models.Domain;
using NzWalks.API.Models.DTO;
using System.Threading.Tasks;

namespace NzWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController(NZWalksDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var regions = await dbContext.Regions.ToListAsync();

            var regionsDto = regions.Select(region =>
            {
                return new RegionDto(region.Id, region.Name, region.Code, region.RegionImageUrl);
            });
            return Ok(regionsDto);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var region = await dbContext.Regions.FindAsync(id);
            if (region is not null) 
            {
                var regionDto = new RegionDto(region.Id, region.Name, region.Code, region.RegionImageUrl);
                return Ok(regionDto); 
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            var regionDomainModel = new Region
            {
                Name = addRegionRequestDto.Name,
                Code = addRegionRequestDto.Code,
                RegionImageUrl = addRegionRequestDto.RegionImageUrl
            };

            await dbContext.Regions.AddAsync(regionDomainModel);
            await dbContext.SaveChangesAsync();

            var regionDto = new RegionDto(regionDomainModel.Id, regionDomainModel.Name, regionDomainModel.Code, regionDomainModel.RegionImageUrl);

            return CreatedAtAction(nameof(GetById), new { id = regionDomainModel.Id }, regionDto);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionDto updateRegionDto)
        {
            var regionDomainModel = await dbContext.Regions.FindAsync(id);

            if (regionDomainModel is null) return NotFound();

            regionDomainModel.Code = updateRegionDto.Code;
            regionDomainModel.Name = updateRegionDto.Name;
            regionDomainModel.RegionImageUrl = updateRegionDto.RegionImageUrl;

            await dbContext.SaveChangesAsync();

            var regionDto = new RegionDto(
                regionDomainModel.Id, 
                regionDomainModel.Name, 
                regionDomainModel.Code,
                regionDomainModel.RegionImageUrl
            );

            return Ok(regionDto);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var region = await dbContext.Regions.FindAsync(id);
            if (region is null) return NotFound();

            dbContext.Regions.Remove(region);
            await dbContext.SaveChangesAsync();

            var regionDto = new RegionDto(
                region.Id,
                region.Name,
                region.Code,
                region.RegionImageUrl
            );
            return Ok(regionDto);
        }
    }
}

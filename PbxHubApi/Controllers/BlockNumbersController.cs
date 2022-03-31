using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Wrappers;
using PbxHubApi.Services;
using PbxHubApi.Common.CallBlockingModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Enables the user to create change and delete BlockNumbers
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BlockNumbersController : ControllerBase
    {
        private readonly IBlockNumberService _bns;
        private readonly IClientService _cs;

        /// <summary>
        /// Enables the user to create, change, and delete the Blocked Number for their system
        /// </summary>
        /// <param name="bns"></param>
        /// <param name="cs"></param>
        public BlockNumbersController(
            IBlockNumberService bns, IClientService cs)
        {
            _bns = bns;
            _cs = cs;
        }

        /// <summary>
        /// Create the New Block Number
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="bn"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<BlockNumber>> Create(
            [FromRoute] int clientId, [FromBody] BlockNumber bn)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound();
            }

            var blockNumber = await _bns.CreateBlockNumber(clientId, bn);

            return blockNumber != null ? Ok(new Response<BlockNumber>(blockNumber, "New BlockNumber war Created Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Returns the information for the specified BlockNumber
        /// </summary>
        /// <param name="blockNumberId"></param>
        /// <returns></returns>
        [HttpGet("{blockNumberId}")]
        public async Task<ActionResult<BlockNumber>> Get(
            [FromRoute] int blockNumberId)
        {
            if (!await _bns.BlockNumberExistsById(blockNumberId))
            {
                return NotFound();
            }

            var blockNumber = await _bns.GetBlockNumberById(blockNumberId);
            return blockNumber != null ? Ok(new Response<BlockNumber>(blockNumber)) : NotFound();
        }

        /// <summary>
        /// Allows you to adjust the settings for the passed in BlockNumber
        /// </summary>
        /// <param name="blockNumberId"></param>
        /// <param name="bn"></param>
        /// <returns></returns>
        [HttpPut("{blockNumberId}")]
        public async Task<ActionResult<BlockNumber>> Update(
            [FromRoute] int blockNumberId, [FromBody] BlockNumber bn)
        {
            if (blockNumberId != bn.Id)
            {
                return BadRequest();
            }

            if (!await _bns.BlockNumberExistsById(blockNumberId))
            {
                return NotFound();
            }

            var blockNumber = await _bns.UpdateBlockNumber(blockNumberId, bn);

            return blockNumber != null ? Ok(new Response<BlockNumber>(blockNumber, "BlockNumber was Updated Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Removes an BlockNumber from the system.
        /// </summary>
        /// <param name="blockNumberId"></param>
        /// <returns></returns>
        [HttpDelete("{blockNumberId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int blockNumberId)
        {
            if (!await _bns.BlockNumberExistsById(blockNumberId))
            {
                return NotFound();
            }

            return await _bns.DeleteBlockNumber(blockNumberId) ? NoContent() : BadRequest();
        }
    }
}

using Application.User;
using Application.User.Request;
using Common.Exceptions;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRespository _userRespository;
        public UsersController(
            IUserRespository userRespository) : base()
        {
            _userRespository = userRespository;
        }
        [HttpGet]
        public IActionResult Filter([FromQuery] FilterUserRequest request)
        {
            try
            {
                return StatusCode(StatusCodes.Status200OK, _userRespository.Filter(request));
            }
            catch (AppException)
            {
                throw; // Rethrow AppException to be handled by ErrorHandlerMiddleware
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPost]
        public IActionResult Add([FromBody] CreateUserRequest request)
        {
            try
            {
                return StatusCode(StatusCodes.Status200OK, _userRespository.Create(request));
            }
            catch (AppException)
            {
                throw; // Rethrow AppException to be handled by ErrorHandlerMiddleware
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }
        [HttpGet("{id}")]
        public IActionResult GetDetailById(Guid id)
        {
            try
            {
                return StatusCode(StatusCodes.Status200OK, _userRespository.GetDetailById(id));
            }
            catch (AppException)
            {
                throw; // Rethrow AppException to be handled by ErrorHandlerMiddleware
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }
        [HttpPut]
        public IActionResult Update([FromBody] UpdateUserRequest request)
        {
            try
            {
                return StatusCode(StatusCodes.Status200OK, _userRespository.Update(request));
            }
            catch(AppException)
            {
                throw; // Rethrow AppException to be handled by ErrorHandlerMiddleware
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                return StatusCode(StatusCodes.Status200OK, _userRespository.DeleteById(id));
            }
            catch (AppException)
            {
                throw; // Rethrow AppException to be handled by ErrorHandlerMiddleware
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}

using Application.DTOs.Internal;
using Application.DTOs.Search.Requests;
using Application.DTOs.User.Request;
using Application.DTOs.User.Response;
using Application.DTOs.Users.Responses;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserAuthRepository _userAuthRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUserRepository userService, IUnitOfWork unitOfWork, IUserAuthRepository userAuthRepository)
        {
            _userRepository = userService;
            _unitOfWork = unitOfWork;
            _userAuthRepository = userAuthRepository;
        }

        #region Get
        public async Task<MyUserInfoResponse> GetMyUserInfoAsync(long userId, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            return new MyUserInfoResponse()
            {
                Name = user.Name,
                Username = user.Username,
                Email = user.Email,
                ImageUrl = user.PictureUrl
            };
        }

        public async Task<ShortUserInfoResponse> GetMyShortUserInfoAsync(long userId, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            return new ShortUserInfoResponse()
            {
                Name = user.Name,
                Id = user.PublicId.ToString(),
                PictureUrl = user.PictureUrl
            };
        }

        public async Task<ProfileUserInfoResponse> GetProfileUserInfoAsync(Guid publicUserId, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByPublicIdAsync(publicUserId, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            return new ProfileUserInfoResponse()
            {
                Id = user.PublicId,
                Name = user.Name,
                Username = user.Username,
                ImageUrl = user.PictureUrl
            };
        }

        public async Task<List<ShortUserInfoResponse>> GetUsersBySearchRequestAsync(long userId, SearchRequest request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetBySearchRequestAsync(userId, request, cancellationToken);
            return users.Select(x => new ShortUserInfoResponse()
            {
                Id = x.PublicId.ToString(),
                Name = x.Name,
                Username = x.Username,
                PictureUrl = x.PictureUrl
            }).ToList();
        }
        #endregion

        #region Update
        public async Task UpdateNameAsync(long userId, UpdateNameRequest request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            var normalizedName = StringUtils.GetNormalizedName(request.Name);
            user.Name = normalizedName;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateUsernameAsync(long userId, UpdateUsernameRequest request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            var normalizedUsername = StringUtils.GetNormalizedUserName(request.Username);

            if (request.Username != normalizedUsername)
                throw new Exception(DomainErrors.UserNameNotValid);

            if (user.Username == request.Username)
                return;

            user.Username = normalizedUsername;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateImageAsync(long userId, string imageUrl, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            user.PictureUrl = imageUrl;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        #endregion

        public async Task<bool> IsUsernameValidAsync(string username, CancellationToken cancellationToken)
        {
            var usernameTaken = await _userRepository.IsUsernameTakenAsync(username, cancellationToken);
            return !usernameTaken;
        }

        public async Task<long> CreateUser(CreateUserRequest request, CancellationToken ct)
        {
            var user = new User(request.Email, request.Username, request.Name, request.ImageUrl);
            await _userAuthRepository.AddAsync(user, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return user.Id;
        }
    }
}
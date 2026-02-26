using Cysharp.Threading.Tasks;
using Project.Enums;

namespace Project.Interfaces
{
    public interface ISceneLoaderService
    {
        public UniTask LoadScene(CurrentScene scene);
    }
}
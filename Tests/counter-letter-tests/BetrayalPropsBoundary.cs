// 测试替身：为 counter-letter-tests 补齐 DarkCuisineStoryEvents 编译所需的两个边界符号。
// - UnityEngine.Random：DarkCuisineStoryEvents.QueueBetrayal 用它选场景（测试主流程未触发 QueueBetrayal）。
// - DarkCuisineBetrayalProps.TryDeliver：DeliverPending 的报复道具投递入口（测试路径下 betrayal_prop_pending 恒为 0，不会被真正调用）。
// 保持只读/最小行为，不模拟真实投递逻辑。
namespace UnityEngine {
 public static class Random {
  public static int Range(int minInclusive, int maxExclusive) { return minInclusive; }
 }
}

public static class DarkCuisineBetrayalProps {
 public static bool TryDeliver(int index) { return false; }
}

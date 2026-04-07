#import "UnityAppController.h"

@interface UPMPoCAppController : UnityAppController

@end

@implementation UPMPoCAppController

- (BOOL)application:(UIApplication *)application didFinishLaunchingWithOptions:(NSDictionary *)launchOptions
{
    return [super application:application didFinishLaunchingWithOptions:launchOptions];
}

- (BOOL)application:(UIApplication *)app openURL:(NSURL *)url options:(NSDictionary<UIApplicationOpenURLOptionsKey,id> *)options
{
    return [super application:app openURL:url options:options];
}

@end

IMPL_APP_CONTROLLER_SUBCLASS(UPMPoCAppController)

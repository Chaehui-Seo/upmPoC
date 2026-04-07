#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

@interface UPMPoCNativeCallbackPayload : NSObject

+ (instancetype)payloadWithIdentifier:(NSString *)identifier value:(NSDictionary *)value;

- (instancetype)initWithIdentifier:(NSString *)identifier value:(NSDictionary *)value;
- (void)sendMessage;

@end

NS_ASSUME_NONNULL_END

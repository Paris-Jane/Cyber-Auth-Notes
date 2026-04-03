/** Response shape from POST /api/auth/manage/2fa (ASP.NET Core Identity map). */
export interface TwoFactorStatus {
    sharedKey: string | null;
    recoveryCodesLeft: number;
    recoveryCodes: string[] | null;
    isTwoFactorEnabled: boolean;
    isMachineRemembered: boolean;
}

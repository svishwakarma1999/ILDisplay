export class User {
    constructor(
        public userId: string = '',
        public email: string = '',
        public localId: string = '',
        private _token: string = '',
        private expirationDate: Date,
        public roleId: number = 0,
        public param1: string = '',
        // public Token:any,
        // public RefreshToken:any
    ) { }

    get token() {
        if (new Date() > this.expirationDate) {
            return null;
        }
        return this._token;
    }
}
